using System;
using System.Collections.Generic;
using System.Linq;

namespace AssemblyZero.Domain.EP04
{
    public enum FounderMiniGame { None = 0, ContractStamp = 1, OverclockSlider = 2, LaserKnife = 3 }

    [Serializable] public sealed class NarrativeProgress
    {
        public int Version, Founder, Line, Factory=1, QualityMode, QualityStreak, ValidationCycles, Order, ContextFactory=1;
        public string FounderName="厂长", Active="", LastDelivery="", LastProduct="", ProductId="", LogKey="";
        public bool IdentityChosen, Legacy, ValidationAccepted, Disabled, AiDeferred;
        public bool IdentityLocked, StampBonusClaimed, OverclockBonusClaimed, LaserKnifeClaimed;
        public int OverclockMhz, LaserScore;
        public List<string> Completed=new List<string>(), Pending=new List<string>();
        public List<string> History=new List<string>(), SeenBanter=new List<string>();
    }

    public sealed class FounderLine
    {
        public string Actor, Text, Expression, Prop, Fx;
        public FounderLine(string actor,string text,string expression="smirk",string prop="",string fx="")
        {Actor=actor;Text=text;Expression=expression;Prop=prop;Fx=fx;}
    }

    public sealed class FounderScene
    {
        public string Id, Title, Chapter, Location, Art, Card;
        public BuildingKind FocusBuilding;
        public float Zoom;
        public FounderMiniGame MiniGame;
        public FounderLine[] Lines;
        public FounderScene(string id,string title,string chapter,string location,string art,string card,
            BuildingKind focus,float zoom,FounderMiniGame miniGame,params FounderLine[] lines)
        {
            Id=id;Title=title;Chapter=chapter;Location=location;Art=art;Card=card;
            FocusBuilding=focus;Zoom=zoom;MiniGame=miniGame;Lines=lines;
        }
    }

    public sealed class FounderBanter
    {
        public string Key, Actor, Expression, Text;
        public FounderBanter(string key,string actor,string expression,string text)
        {Key=key;Actor=actor;Expression=expression;Text=text;}
    }

    // Engine-independent black-comedy startup campaign + Leather-Jacket Master arc.
    public static class FounderStory
    {
        public static readonly FounderScene[] Scenes={
            new FounderScene("intro","三千块与焊武帝","序章 / 草台开张","星铸 · 城中村赛博车间","suhan",
                "账上仅剩启动金，仓库备有 12 套散片 · 补齐总装、检测、包装即可投产",
                BuildingKind.Warehouse,10.2f,FounderMiniGame.None,
                new FounderLine("suhan","老大！房东刚把电闸拉了一半，账上就这点钱，你管这破车库叫“颠覆显卡界”？！","panic","","shake"),
                new FounderLine("player","慌什么！仓库里躺着十二套散片，烙铁一响黄金万两，今天星铸正式挂牌！"),
                new FounderLine("suhan","行行行，大厂裸辞的幕后厂长画饼就是香！板卡机我通宵焊通了，后半截产线还秃着呢。","smirk"),
                new FounderLine("suhan","而且卷帘门外有个顶着黑眼圈的疯女人抱着主机狂砸门，喊着买不到显卡就要跳天台了！","focus"),
                new FounderLine("player","开门迎客！记住厂训：只要散热风扇转得比救护车快，就没有交不出的神卡！"),
                new FounderLine("suhan","收到！先把【总装、检测、包装】摆上地面青色工位，准备接第一单救命钱喽！","cheer","","spark")),

            new FounderScene("contract1","跳票前夜的催命导演","第一幕 / 救命首单","星铸 · 样卡静电台","prop_contract",
                "加急合同 · 盖章拍板验收条款，双工位军令状可获 ¥180 加急定金",
                BuildingKind.Tester,9.6f,FounderMiniGame.ContractStamp,
                new FounderLine("studio","救命啊老板！明早新品节就要交实机宣传片，工作室连烧三张二手矿卡了！","frantic","prop_contract","slam"),
                new FounderLine("suhan","嚯，这黑眼圈比导热垫还厚！姐你先喘口气，冰美式都要洒我电烙铁上了。","smirk","prop_contract"),
                new FounderLine("studio","我现在看谁都像掉帧！给我来三张绝不花屏的新卡，敢塞翻新矿渣我就抱主机住你们车间！","meltdown","prop_contract","shake"),
                new FounderLine("player","许导放心，星铸出品绝无矿渣！当面过检测机，连续三张全绿合格才装盒发货！","smirk","prop_contract"),
                new FounderLine("suhan","老大，签稳妥单工位保底，还是签【双工位军令状】拿她 ¥180 定金救急？抓起红章拍板吧！","focus","prop_contract")),

            new FounderScene("first","夜宵摊的皮衣刀客","第一幕 / 首卡出炉","星铸 · 检测下线口","prop_oven_gpu",
                "首件下线 · 神秘皮衣大叔端着烤箱核弹卡路过车间",
                BuildingKind.GPUAssembly,9.4f,FounderMiniGame.None,
                new FounderLine("suhan","亮了亮了！双风扇起飞、跑分一次过！咱们手搓的第一张亲儿子星铸 S1 下线啦！","cheer","","spark"),
                new FounderLine("laohuang","嗯——空气里有股硅脂刚出炉的焦香味。小作坊焊工挺利索，比我当年刷盘子时强点。","showman","prop_oven_gpu","slam"),
                new FounderLine("suhan","卧槽？！哪来的黑皮衣大叔？大晚上戴隔热手套端着不锈钢烤盘装显卡是几个意思啊！","panic","prop_oven_gpu","shake"),
                new FounderLine("laohuang","路过买炒粉，顺便从烤箱端块核弹卡暖手。记住叔一句名言：买得越多，省得越多！","thumbsup","prop_oven_gpu"),
                new FounderLine("player","这锃亮的黑皮衣，这慈祥又危险的笑容……难道是传说中一刀切出三档卡的皮衣教父？！"),
                new FounderLine("laohuang","先把首批三连检跑稳。等你哪天敢自己开模做新卡，叔亲自来教你什么叫【精准刀法】！","knife","prop_oven_gpu")),

            new FounderScene("delivery1","片尾鸣谢与土豪来电","第一幕 / 首单回款","星铸 · 出货装卸口","client_studio",
                "首单结算完成 · 订单板与二号厂址资格已解锁",
                BuildingKind.Sales,10.0f,FounderMiniGame.None,
                new FounderLine("studio","呜呜呜跑通了！四千帧丝滑渲染零报错，你们简直是独立游戏界的活菩萨！","moved","","spark"),
                new FounderLine("suhan","{delivery}","smirk"),
                new FounderLine("player","小意思！记得在游戏片尾鸣谢名单里，把“星铸显卡”打成七彩跑马灯大字！"),
                new FounderLine("studio","包在我身上！对了，刚有个戴大金链子的装机大主播看上你们的卡，举着云台往这冲呢！","frantic"),
                new FounderLine("suhan","八张装机大单要来了！不过仓库只剩 1 个散热器，接单前记得备足铝材或采购散热器！","focus")),

            new FounderScene("contract2","老铁双击666现场烤机","第一幕 / 直播验货","星铸 · 狂飙超频架","prop_oc_rig",
                "直播验货 · 把核心频率推入绿色狂暴甜点区，赢取直播间打赏与口碑",
                BuildingKind.Manufacturer,9.6f,FounderMiniGame.OverclockSlider,
                new FounderLine("gaming","家人们双击 666！今天大金带十万卡吧老铁突袭城中村神秘卡厂，现场直播极限烤机！","hype","prop_oc_rig","slam"),
                new FounderLine("suhan","喂喂别拿直播补光灯怼我护目镜啊！八张网吧主力机订单是吧？先验货再整活！","panic","prop_oc_rig"),
                new FounderLine("gaming","光能亮机可糊弄不了全网老哥！敢不敢当着镜头拉一波极限频率，跑分过关当场刷火箭签单！","doubt","prop_oc_rig"),
                new FounderLine("player","阿焊，把液冷超频测试架抬上来！今天不把风扇拉出推背感，大金哥兜里的钞票都烫手！","smirk","prop_oc_rig"),
                new FounderLine("suhan","超频推子交给你了老大！稳稳卡进【绿色狂暴甜点区】封神，手滑推爆红区可就当场蓝屏社死啦！","focus","prop_oc_rig")),

            new FounderScene("product","老黄真传 · 祖传激光刀法","支线高能 / 自研神卡","星铸 · 核心开模台","prop_wafer_die",
                "{product} · 用皮衣教父的激光卡尺切中晶圆甜点区，赢取开光溢价认证",
                BuildingKind.GPUAssembly,9.3f,FounderMiniGame.LaserKnife,
                new FounderLine("suhan","快看实时预览台！咱们首款自研型号【{product}】定型啦，这装甲线条帅到犯规！","cheer","sku_preview","spark"),
                new FounderLine("laohuang","外壳够骚，但灵魂在晶圆里。来，叔说到做到——手把手传授你祖传【激光卡尺刀法】！","knife","prop_wafer_die","slam"),
                new FounderLine("player","大师请赐教！是不是显存位宽精准切一刀，明年换个贴纸还能再卖个 Super 版？","smirk","prop_wafer_die"),
                new FounderLine("laohuang","深得我心！满血核心漏电烫手，砍太狠又变亮机废铁。唯独中间那一刀，叫作利润的艺术！","showman","prop_wafer_die"),
                new FounderLine("suhan","激光卡尺正在扫描晶圆！看准游标冲进【黄金甜点区】果断下刀，给咱的新卡开光封神！","focus","prop_wafer_die")),

            new FounderScene("ai_invite","把变压器焊进机柜的狂人","第二幕 / 算力狂潮","星铸 · 研发与机房区","client_research",
                "算力试炼 · 搭建机柜并保持 4 张有效自产卡，完成 3 轮算力服务结算",
                BuildingKind.Lab,10.0f,FounderMiniGame.None,
                new FounderLine("research","一张张卖零售卡太慢了！我是深脉首席顾清禾——把你们自产好卡锁进机柜，我要包场训大模型！","obsessed","","slam"),
                new FounderLine("suhan","大姐你冷静点！显卡卖出去是真金白银，锁自己机柜里那是分分钟都在烧电费啊！","panic"),
                new FounderLine("research","格局打开！卖卡只赚一次辛苦钱，算力租赁是躺着收过路费的印钞机。先跑通 4 卡 3 轮结算证明实力！","cool"),
                new FounderLine("laohuang","她没疯。显卡的尽头从来不是打游戏，而是算力王座——敢接这单，我穿满配黑皮衣来验收你的机房！","king","prop_oven_gpu","zoom"),
                new FounderLine("player","连皮衣教父都正式下战书了？接！建算力机柜、拉满供电冷却，向算力帝国进军！")),

            new FounderScene("compute","黑皮衣王者归来 · 终极认证","第二幕终章 / 王者归来","星铸 · 算力矩阵中心","prop_oven_gpu",
                "试炼通关 · 皮衣教父正式认证星铸算力集群，自动印钞引擎全面成型",
                BuildingKind.ComputeRack,9.2f,FounderMiniGame.None,
                new FounderLine("laohuang","三轮满载零掉卡，供电冷却稳如泰山……好一座草根逆袭的赛博机房！今天，我宣布算力界有你一号！","king","prop_oven_gpu","slam"),
                new FounderLine("research","深脉集群压测满分通过！服务租金正源源不断打入账本，你们真正掌控了算力印钞机。","impressed"),
                new FounderLine("suhan","呜哇，当初差点被拉电闸的城中村小破厂，现在连皮衣老黄都穿着战袍来给咱们鼓掌站台！","cheer","","spark"),
                new FounderLine("laohuang","这盘刚出炉的金甲核弹样卡送你们镇厂！记住：算力永不眠，买得越多，赚得越狠！","thumbsup","prop_oven_gpu","spark"),
                new FounderLine("player","谢教父赐卡！阿焊，把自动采购和算力矩阵全功率拉满——星铸传奇，现在才真正开始！")),

            new FounderScene("horizon","电表转冒烟了，下一站近地轨道？","终局彩蛋 / 远景预告","星铸 · 算力总控台","laohuang",
                "后续篇章预告 · 地面双厂与次世代核心已全面开放，能源与轨道篇敬请期待",
                BuildingKind.ComputeRack,10.4f,FounderMiniGame.None,
                new FounderLine("research","坏消息：整条街的变压器快被我们的机柜吸干了。好消息：能源站送来了神秘深空储能晶核报告。","warning"),
                new FounderLine("suhan","合着地球的电表已经追不上咱们的显卡风扇了？下一步是不是得把传送带铺到太空去？！","smirk"),
                new FounderLine("laohuang","宇宙真空零下两百七十度，天然免液氮超频圣地！先把地面两座大厂做大做强，下次叔带你们上轨道烤卡！","showman"),
                new FounderLine("player","目标星辰大海！继续迭代新一代核心，把每一张星铸神卡卖遍全城！")),

            new FounderScene("recap","满血归位，产线继续狂飙","战役接续 / 现场简报","星铸 · 城中村赛博车间","suhan",
                "存档进度已无缝接续 · 原有产线、资金、库存与订单全部就位",
                BuildingKind.Warehouse,10.4f,FounderMiniGame.None,
                new FounderLine("suhan","哟老大你可算回车间啦！账本、库存和传送带我都替你盯得死死的，一颗螺丝都没丢！","smirk"),
                new FounderLine("player","干得漂亮阿焊，报一下咱们眼下的头号发财目标！"),
                new FounderLine("suhan","左上角目标卡和顶栏【剧场档案】随时待命，咱们接着手搓神卡大杀四方喽！","cheer"))
        };

        public static readonly FounderBanter[] Banters={
            new FounderBanter("banter_machine","suhan","cheer","漂亮！新机台落地自动接通传送带，这手感比我焊电容还丝滑！"),
            new FounderBanter("banter_defect","suhan","panic","抓到一张花屏次品卡！别扔啊老大，上返修台回炉或者贴标『丐版』卖电商照样回血！"),
            new FounderBanter("banter_early","studio","moved","神速发货！15% 提前交付奖金打你们账上了，星铸永远的神！"),
            new FounderBanter("banter_mining","gaming","rich","老铁们疯了！挖矿潮爆发，矿老板提着麻袋在门口抢卡，标准版暴涨 30%！"),
            new FounderBanter("banter_ai","research","obsessed","AI 算力荒全面井喷！静音与大显存卡溢价 40%，产线全速开火！"),
            new FounderBanter("banter_crash","laohuang","knife","矿难二手卡砸盘？稳住别慌，把好卡插进自家算力机柜，收服务费才是铁饭碗！"),
            new FounderBanter("banter_shortage","suhan","focus","上游闹芯片荒了！核心涨价限购还容易出次品，赶紧盯紧采购和返修台！")
        };

        public static FounderScene Find(string id)=>Scenes.FirstOrDefault(s=>s.Id==id);
        public static string DefaultName(int founder)=>founder==1?"沈工":"厂长";
        public static string PartnerName(int founder)=>"苏焊（阿焊）";
        public static string CleanName(string name,int founder)
        {
            var clean=new string((name??"").Trim().Where(c=>!char.IsControl(c)&&c!='<'&&c!='>').Take(12).ToArray());
            return string.IsNullOrWhiteSpace(clean)?DefaultName(founder):clean;
        }
        public static string ActorName(string actor,string bossName)=>actor switch
        {
            "player"=>string.IsNullOrWhiteSpace(bossName)?"厂长":bossName,
            "suhan" or "partner"=>"苏焊 · 阿焊",
            "laohuang"=>"皮衣老黄",
            "studio"=>"许岚",
            "gaming"=>"周大金",
            "research"=>"顾清禾",
            _=>actor
        };
        public static string ActorRole(string actor)=>actor switch
        {
            "player"=>"幕后主理人 / 野生架构师",
            "suhan" or "partner"=>"焊武帝 / 车间首席总工",
            "laohuang"=>"皮衣刀客 / 显卡界传奇教父",
            "studio"=>"晨湾独立游戏 / 催命女导演",
            "gaming"=>"星河电竞馆 / 硬核带货主播",
            "research"=>"深脉 AI / 算力狂人首席",
            _=>"神秘访客"
        };
    }

    public sealed partial class WorldSimulation
    {
        public NarrativeProgress Narrative=>State.Hardware.Story;
        private void InitializeNarrative(bool restored)
        {
            var h=State.Hardware;
            if(h.Story==null||h.Story.Version==0)h.Story=new NarrativeProgress{Version=2,Legacy=restored};
            var n=h.Story;
            n.Completed??=new List<string>();n.Pending??=new List<string>();n.History??=new List<string>();n.SeenBanter??=new List<string>();
            if(string.IsNullOrWhiteSpace(n.FounderName))n.FounderName="厂长";
            if(restored&&n.Legacy&&!n.IdentityChosen)
            {
                if(h.FirstProductTick>0)MarkNarrative("first");
                if(h.ScriptedDone>=1){MarkNarrative("contract1");MarkNarrative("delivery1");}
                if(h.ScriptedDone>=2)MarkNarrative("contract2");
                n.IdentityChosen=true;n.IdentityLocked=true;
                QueueNarrative("recap");ObserveNarrative();
                return;
            }
            // First-person Boss perspective starts ready immediately with zero blocking identity form.
            if(!n.IdentityChosen)
            {
                n.IdentityChosen=true;
                QueueNarrative(n.Legacy?"recap":"intro");
                ObserveNarrative();
            }
        }
        public void ChooseFounder(int founder,string name)
        {
            var n=Narrative;if(n.IdentityLocked)return;
            n.Founder=founder==1?1:0;n.FounderName=FounderStory.CleanName(name,n.Founder);
            n.IdentityChosen=true;n.IdentityLocked=true;
            QueueNarrative(n.Legacy?"recap":"intro");ObserveNarrative();
        }
        private void MarkNarrative(string id){if(!Narrative.Completed.Contains(id))Narrative.Completed.Add(id);}
        public void QueueNarrative(string id)
        {
            var n=Narrative;if(!n.IdentityChosen||n.Disabled||n.Completed.Contains(id)||n.Pending.Contains(id)||n.Active==id)return;
            n.Pending.Add(id);
        }
        public void CompleteNarrative(string id)
        {
            MarkNarrative(id);Narrative.Pending.Remove(id);
            if(Narrative.Active==id){Narrative.Active="";Narrative.Line=0;}
            ObserveNarrative();
        }
        public void ObserveNarrative()
        {
            var h=State.Hardware;var n=Narrative;if(!n.IdentityChosen||n.Disabled)return;
            if(h.FirstProductTick>0)QueueNarrative("first");
            if(h.ScriptedDone>=1)QueueNarrative("delivery1");
            if(h.ScriptedDone>=2&&!n.AiDeferred)QueueNarrative("ai_invite");
            if(n.ValidationAccepted&&n.ValidationCycles>=3)QueueNarrative("compute");
            if(n.Completed.Contains("compute"))QueueNarrative("horizon");
            if(h.Skus.Any(s=>s.Id.StartsWith("c")))
            {
                if(string.IsNullOrEmpty(n.ProductId)){var first=h.Skus.First(s=>s.Id.StartsWith("c"));n.ProductId=first.Id;n.LastProduct=first.Name;}
                QueueNarrative("product");
            }
        }
        public FounderBanter PollLiveBanter()
        {
            var h=State.Hardware;var n=Narrative;if(n==null||n.Disabled)return null;
            n.SeenBanter??=new List<string>();
            FounderBanter TryFire(string key)
            {
                if(n.SeenBanter.Contains(key))return null;
                var b=FounderStory.Banters.FirstOrDefault(x=>x.Key==key);
                if(b!=null)n.SeenBanter.Add(key);
                return b;
            }
            if(State.Nodes.Any(x=>x.Kind==BuildingKind.GPUAssembly||x.Kind==BuildingKind.Tester)){var b=TryFire("banter_machine");if(b!=null)return b;}
            if(State.Nodes.SelectMany(x=>x.Input.Concat(x.Output)).Any(g=>g.Material==HardwareCatalog.Defect)){var b=TryFire("banter_defect");if(b!=null)return b;}
            if(h.Settlements.Any(s=>s.Grade==DeliveryGrade.Early)){var b=TryFire("banter_early");if(b!=null)return b;}
            var ev=CurrentEvent?.Id;
            if(!string.IsNullOrEmpty(ev)){var b=TryFire("banter_"+ev);if(b!=null)return b;}
            return null;
        }
        public string ApplyContractStampBonus(int qualityMode)
        {
            var n=Narrative;if(n.StampBonusClaimed)return "";
            n.StampBonusClaimed=true;
            if(qualityMode==2&&State.Money<=int.MaxValue-18000)
            {
                Earn(18000,"军令状加急定金");AdjustReputation(2);Revision++;
                return "军令状拍章生效！许导当场预支 ¥180.00 加急定金，口碑 +2！";
            }
            return "稳妥合同已盖章生效！连续 3 张合格即可放行发货。";
        }
        public string ApplyOverclockBonus(int mhz)
        {
            var n=Narrative;n.OverclockMhz=mhz;if(n.OverclockBonusClaimed)return "";
            n.OverclockBonusClaimed=true;
            if(mhz>=2650&&mhz<=2880&&State.Money<=int.MaxValue-15000)
            {
                Earn(15000,"直播间火箭打赏");AdjustReputation(4);Revision++;
                return "狂暴 "+mhz+" MHz 甜点超频封神！直播间刷爆火箭 +¥150.00，口碑 +4！";
            }
            AdjustReputation(1);Revision++;
            return "稳健频率 "+mhz+" MHz 烤机通过！口碑 +1，八张网吧单正式生效。";
        }
        public string ApplyLaserKnifeBonus(int score)
        {
            var n=Narrative;n.LaserScore=score;if(n.LaserKnifeClaimed)return "";
            n.LaserKnifeClaimed=true;
            var sweet=score>=75;
            var sku=Sku(n.ProductId);
            if(sku!=null)sku.Score=Math.Min(99,sku.Score+(sweet?8:4));
            AdjustReputation(sweet?5:2);Revision++;
            return sweet
                ?"皮衣老黄大拇指认证！精准刀法评分 "+score+"，型号竞争力 +8，口碑 +5！"
                :"激光裁切完成（评分 "+score+"）！型号竞争力 +4，口碑 +2！";
        }
        public bool NarrativeQualityReady(int factory)=>!Narrative.IdentityChosen||Narrative.QualityMode==0||
            Narrative.QualityStreak>=3&&State.Nodes.Count(n=>n.Factory==factory&&n.Kind==BuildingKind.Tester&&!n.PendingRemove)>=(Narrative.QualityMode==2?2:1);
        private void ObserveNarrativeTest(BusinessNode node,bool passed)
        {
            var n=Narrative;if(!n.IdentityChosen||n.QualityMode==0||State.Hardware.ScriptedDone>0||node.Factory!=n.Factory)return;
            n.QualityStreak=passed?Math.Min(3,n.QualityStreak+1):0;
        }
        public void StartNarrativeValidation(int factory)
        {
            var n=Narrative;if(n.ValidationAccepted)return;n.Factory=factory;n.ValidationAccepted=true;n.ValidationCycles=0;
        }
        private void ObserveNarrativeCompute(int factory,int active)
        {
            var n=Narrative;if(n.ValidationAccepted&&n.Factory==factory&&active>=4)n.ValidationCycles=Math.Min(3,n.ValidationCycles+1);
        }
        public string NarrativeGoal()
        {
            var n=Narrative;if(!n.IdentityChosen)return "迎接开张首单，打通第一条显卡产线";
            if(n.Disabled)return "自由狂飙经营中";
            if(State.Hardware.ScriptedDone==0&&n.QualityMode>0)return "首单军令状 · 连续全绿合格 "+n.QualityStreak+" / 3 · 检测机 "+State.Nodes.Count(x=>x.Factory==n.Factory&&x.Kind==BuildingKind.Tester&&!x.PendingRemove)+" / "+(n.QualityMode==2?2:1);
            if(n.ValidationAccepted&&!n.Completed.Contains("compute"))return "老黄算力试炼 · 有效上架卡 "+EffectiveCards(n.Factory)+" / 4 · 服务结算 "+n.ValidationCycles+" / 3";
            return n.Completed.Contains("horizon")?"皮衣教父认证达成 · 冲击次世代核心与双厂霸业":State.Hardware.ScriptedDone<2?"搞定奇葩客户首单与直播装机单，打响华强北名号":"迎战深脉与皮衣老黄，搭建自营算力印钞机";
        }
    }
}
