import sys

path = r'D:\TapGame\MobileGame\Assets\Scripts\SceneTransitionManager.cs'
with open(path, 'r', encoding='utf-8') as f:
    content = f.read()

# Replace TriangleGraphic with TriangleImage
old_class = """public class TriangleGraphic : UnityEngine.UI.Graphic
{
    public Texture texture;
    public Vector2[] vertices = new Vector2[3];
    public Vector2[] uvs = new Vector2[3];

    public override Texture mainTexture => texture != null ? texture : Texture2D.whiteTexture;

    protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper vh)
    {
        vh.Clear();
        UIVertex vert = UIVertex.simpleVert;
        vert.color = this.color;

        for (int i = 0; i < 3; i++)
        {
            vert.position = vertices[i];
            vert.uv0 = uvs[i];
            vh.AddVert(vert);
        }

        vh.AddTriangle(0, 2, 1);
        vh.AddTriangle(0, 1, 2);
    }
}"""

new_class = """public class TriangleImage : UnityEngine.UI.RawImage
{
    public Vector2[] customVertices = new Vector2[3];
    public Vector2[] customUvs = new Vector2[3];

    protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper vh)
    {
        vh.Clear();
        UIVertex vert = UIVertex.simpleVert;
        vert.color = this.color;

        for (int i = 0; i < 3; i++)
        {
            vert.position = customVertices[i];
            vert.uv0 = customUvs[i];
            vh.AddVert(vert);
        }

        vh.AddTriangle(0, 2, 1);
        vh.AddTriangle(0, 1, 2);
    }
}"""
content = content.replace(old_class, new_class)

# Replace TriangleGraphic usage
content = content.replace("TriangleGraphic", "TriangleImage")
content = content.replace("triangleGraphic", "triangleImage")
content = content.replace("graphic.vertices", "graphic.customVertices")
content = content.replace("graphic.uvs", "graphic.customUvs")

# Add extra yield return null to prevent Time.deltaTime spike skip
spike_old = """        SceneManager.LoadScene(sceneName);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBgmForScene(sceneName);
        }

        yield return null;"""

spike_new = """        SceneManager.LoadScene(sceneName);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBgmForScene(sceneName);
        }

        // SceneManager.LoadSceneによる巨大なTime.deltaTimeスパイクを完全に無視するため、2フレーム待機します。
        yield return null;
        yield return null;"""

content = content.replace(spike_old, spike_new)

with open(path, 'w', encoding='utf-8') as f:
    f.write(content)

print('fix3 successful')
