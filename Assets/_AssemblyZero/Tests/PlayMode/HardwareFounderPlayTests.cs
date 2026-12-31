using System.Collections;
using System.Linq;
using AssemblyZero.Domain.EP04;
using AssemblyZero.Unity.EP04;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AssemblyZero.Tests
{
    public sealed class HardwareFounderPlayTests
    {
        private HardwareGame game;
        private IEnumerator Open()
        {
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_AssemblyZero/Scenes/Hardware_Business.unity", new LoadSceneParameters(LoadSceneMode.Single));
#else
            yield return SceneManager.LoadSceneAsync("Hardware_Business");
#endif
            yield return null; yield return null;
            game = Object.FindFirstObjectByType<HardwareGame>();
            game.AutosaveEnabled = false;
        }

        private void Finish()
        {
            game.Founder.SkipDialogue();
            game.Founder.GetComponentsInChildren<UnityEngine.UI.Button>().First(b => b.name == "回到工厂 / 继续目标").onClick.Invoke();
        }

        [UnityTest]
        public IEnumerator Founder_BootsDirectlyIntoLiveStageFreezesTicksAndSupportsReplayAndLiveBanter()
        {
            yield return Open();
            Assert.IsTrue(game.Founder.IsBlocking);
            Assert.AreEqual("intro", game.Founder.CurrentScene);
            var tick = game.World.State.Tick;
            var frame = Time.frameCount;
            yield return new WaitForSecondsRealtime(.08f);
            Assert.Greater(Time.frameCount, frame);
            Assert.AreEqual(tick, game.World.State.Tick);

            game.Speed = 4;
            var cash = game.World.State.Money;
            Assert.IsFalse(game.Submit(new WorldCommand { Kind = CommandKind.Build, Building = BuildingKind.Tester, X = 28, Z = 8 }).Success);
            Assert.AreEqual(cash, game.World.State.Money);

            game.Founder.ToggleHidden(); Assert.IsFalse(game.Founder.DialogueVisible); yield return null; game.Founder.ToggleHidden();
            Finish();
            Assert.IsFalse(game.Founder.IsBlocking);
            Assert.AreEqual(4, game.Speed);

            // Live side-comms banter pops in without blocking factory simulation ticks!
            game.Founder.TriggerBanter(FounderStory.Banters[0]);
            Assert.IsTrue(game.Founder.BanterVisible);
            Assert.IsFalse(game.Founder.IsBlocking);
            yield return null; yield return null;
            Assert.Greater(game.World.State.Tick, tick);
            game.Founder.DismissBanter();

            var saved = JsonUtility.ToJson(game.World.State);
            game.Founder.Play("intro", true);
            game.Founder.SkipDialogue();
            game.Founder.GetComponentsInChildren<UnityEngine.UI.Button>().First(b => b.name == "结束回放").onClick.Invoke();
            game.Founder.ResetPresentation();
            Assert.AreEqual(saved, JsonUtility.ToJson(game.World.State), "Replay must not mutate campaign state");
        }

        [UnityTest]
        public IEnumerator Founder_StampAndOverclockMiniGamesDriveRealEconomyAndBsodGag()
        {
            yield return Open();
            Finish();
            var cashBefore = game.World.State.Money;

            // Mini-game 1: Contract Rush Stamp
            game.Founder.RequestContract(1);
            game.Founder.SkipDialogue();
            Assert.AreEqual(HardwareOrderPhase.Available, game.World.State.Hardware.Orders[0].Phase);
            var stampBtn = game.Founder.GetComponentsInChildren<UnityEngine.UI.Button>().First(b => b.name == "Stamp contract button");
            stampBtn.onClick.Invoke();
            yield return new WaitForSecondsRealtime(.32f);
            Assert.AreEqual(HardwareOrderPhase.Active, game.World.State.Hardware.Orders[0].Phase);
            Assert.AreEqual(2, game.World.Narrative.QualityMode);
            Assert.AreEqual(cashBefore + 18000, game.World.State.Money);

            // Spawn scripted order 2 to verify Overclock Slider mini-game (BSOD gag >2880 MHz then sweet-spot lock-in)
            var order2Id = game.World.State.Hardware.NextOrder++;
            var t2 = game.Config.Economy.Hardware.Orders[1];
            game.World.State.Hardware.Orders.Add(new HardwareOrder { Id = order2Id, Template = 2, Material = t2.Material, Quantity = t2.Quantity, UnitPrice = t2.UnitPrice, Name = t2.Name, Spec = t2.Spec, Seconds = t2.Seconds });
            game.Founder.RequestContract(order2Id);
            game.Founder.SkipDialogue();
            game.Founder.CommitOverclock(3120); // Red zone -> non-punitive BSOD gag, stays in scene!
            Assert.IsTrue(game.Founder.ScenePlaying);
            var cashMid = game.World.State.Money;
            game.Founder.CommitOverclock(2760); // Sweet spot -> signs + ¥150 superchat!
            Assert.IsFalse(game.Founder.IsBlocking);
            Assert.AreEqual(cashMid + 15000, game.World.State.Money);
        }

        [UnityTest]
        public IEnumerator Founder_CutoutArtAlphaAndDialogueFitSupportedScales()
        {
            yield return Open();
            foreach (var art in HardwareFounder.RequiredArt)
            {
                var tex = Resources.Load<Texture2D>("Founder/Art/" + art);
                Assert.IsNotNull(tex, art);
                if (tex.isReadable) Assert.AreEqual(0, tex.GetPixel(0, 0).a, art + " must have transparent corners");
            }
            var scaler = game.Hud.GetComponentInChildren<UnityEngine.UI.CanvasScaler>();
            foreach (var scale in new[] { 1f, 1.15f, 1.3f })
            {
                scaler.referenceResolution = new Vector2(1920 / scale, 1080 / scale);
                yield return null;
                Canvas.ForceUpdateCanvases();
                var text = game.Founder.GetComponentsInChildren<TMP_Text>().First(t => t.name == "Dialogue body");
                text.ForceMeshUpdate();
                Assert.IsFalse(text.isTextOverflowing, "Body overflow at " + scale);
                Assert.LessOrEqual(text.textInfo.lineCount, 3);
            }
        }

        [UnityTest]
        public IEnumerator Founder_ProductStoryShows3dPreviewAndRunsLaserKnifeMiniGame()
        {
            yield return Open();
            Finish();
            var result = game.Submit(new WorldCommand { Kind = CommandKind.DesignSku, Name = "星铸皮衣纪念版", Memory = 1, Cooler = HardwareCatalog.Heat, Fans = 2, Length = 1, Shell = 3, Backplate = true, Market = TargetMarket.Gaming });
            Assert.IsTrue(result.Success, result.Message);
            game.World.ObserveNarrative();
            yield return null; yield return null;
            Assert.AreEqual("product", game.Founder.CurrentScene);
            Assert.AreEqual("星铸皮衣纪念版", game.World.Narrative.LastProduct);
            var image = game.Founder.GetComponentsInChildren<UnityEngine.UI.RawImage>().First(i => i.name == "Actual SKU preview");
            Assert.IsNotNull(image.texture);
            Assert.IsInstanceOf<RenderTexture>(image.texture);

            var baseScore = game.World.Sku(game.World.Narrative.ProductId).Score;
            game.Founder.SkipDialogue();
            game.Founder.SliceLaserKnife(.5f);
            Assert.IsFalse(game.Founder.IsBlocking);
            Assert.AreEqual(baseScore + 8, game.World.Sku(game.World.Narrative.ProductId).Score);
        }
    }
}
