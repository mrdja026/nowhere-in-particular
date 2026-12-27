using NUnit.Framework;
using UnityEngine;

namespace FellQA
{
    public class FellChecks
    {
        [TestCase(711)]
        [TestCase(4819)]
        [TestCase(63817)]
        [TestCase(97531)]
        public void DryBasinNeverClaimsTheSnowBelt(int seed)
        {
            var map=new Atlas(seed);
            int xeric=0,high=0,errors=0;
            for(int x=500;x<=2300;x+=24)
            for(int z=500;z<=2300;z+=24){
                var p=map.Sample(x,z);
                if(p.desert>.4f)xeric++;
                if(p.snow>.04f)high++;
                if(p.desert>0 && p.snow>0)errors++;
            }
            Assert.Greater(xeric,0);
            Assert.AreEqual(0,errors);
            TestContext.WriteLine($"dry {xeric}, snow {high}");
        }
        [TestCase("Kestrel",100000)]
        [TestCase("Bonnet",4000)]
        [TestCase("LeftLeaf",8500)]
        [TestCase("RightLeaf",8500)]
        public void FittedPanelsHaveCompleteDataAndUnitNormals(string id,int minimum)
        {
            var go=Lab.Model(id,null);
            try{
                var mesh=go.GetComponent<MeshFilter>().sharedMesh;
                Assert.Greater(mesh.vertexCount,minimum);
                var materials=go.GetComponent<MeshRenderer>().sharedMaterials;
                Assert.AreEqual(materials.Length,mesh.subMeshCount);
                Assert.True(System.Array.TrueForAll(materials,m=>m && m.shader.isSupported));
                Assert.AreEqual(mesh.vertexCount,mesh.uv.Length);
                int invalid=0;
                foreach(var n in mesh.normals)if(!(n.sqrMagnitude>.98f && n.sqrMagnitude<1.02f))invalid++;
                Assert.AreEqual(0,invalid,"zero or invalid normal");
            }finally{Object.DestroyImmediate(go);}
        }
    }
}
