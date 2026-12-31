using UnityEditor;

namespace AssemblyZero.Unity.Editor
{
    public sealed class FounderArtImporter : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if(!assetPath.Contains("/Resources/Founder/Art/"))return;
            var importer=(TextureImporter)assetImporter;
            importer.textureType=TextureImporterType.Default;
            importer.alphaSource=TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency=true;
            importer.isReadable=true;
            importer.mipmapEnabled=false;
            importer.maxTextureSize=2048;
            importer.filterMode=UnityEngine.FilterMode.Bilinear;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.wrapMode=UnityEngine.TextureWrapMode.Clamp;
        }
    }
}
