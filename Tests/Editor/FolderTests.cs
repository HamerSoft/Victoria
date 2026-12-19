using HamerSoft.Victoria.Core.Extractor.Nodes;
using NUnit.Framework;

namespace HamerSoft.Victoria.Tests.Editor
{
    [TestFixture]
    public class FolderTests
    {
        [Test]
        public void Constructor_SetsName()
        {
            var folder = new Folder("Scripts");
            Assert.AreEqual("Scripts", folder.Name);
        }

        [Test]
        public void Constructor_SetsPathToName()
        {
            var folder = new Folder("Scripts");
            Assert.AreEqual("Scripts", folder.Path);
        }

        [Test]
        public void Constructor_ChildrenIsEmpty()
        {
            var folder = new Folder("Scripts");
            Assert.AreEqual(0, folder.Children.Count);
        }

        [Test]
        public void IsLeaf_IsAlwaysFalse()
        {
            var folder = new Folder("Scripts");
            Assert.IsFalse(folder.IsLeaf);
        }

        [Test]
        public void HasChildren_FalseOnNewFolder()
        {
            var folder = new Folder("Scripts");
            Assert.IsFalse(folder.HasChildren);
        }

        [Test]
        public void HasChildren_TrueAfterAddingChildFolder()
        {
            var parent = new Folder("Parent");
            parent.AddChild(new Folder("Child"));
            Assert.IsTrue(parent.HasChildren);
        }

        [Test]
        public void HasChildren_TrueAfterAddingChildAsset()
        {
            var parent = new Folder("Parent");
            parent.AddChild(new Asset { Name = "Script", ContentType = ".cs" });
            Assert.IsTrue(parent.HasChildren);
        }

        [Test]
        public void DetailedName_ReturnsName()
        {
            var folder = new Folder("Scripts");
            Assert.AreEqual("Scripts", folder.DetailedName);
        }

        [Test]
        public void ToString_ReturnsName()
        {
            var folder = new Folder("Scripts");
            Assert.AreEqual("Scripts", folder.ToString());
        }

        [Test]
        public void AddChild_Folder_SetsParent()
        {
            var parent = new Folder("Parent");
            var child = new Folder("Child");
            parent.AddChild(child);
            Assert.AreEqual(parent, child.Parent);
        }

        [Test]
        public void AddChild_Asset_SetsParent()
        {
            var parent = new Folder("Parent");
            var asset = new Asset { Name = "Script", ContentType = ".cs" };
            parent.AddChild(asset);
            Assert.AreEqual(parent, asset.Parent);
        }

        [Test]
        public void AddChild_Folder_ResolvesChildPath()
        {
            var parent = new Folder("Parent");
            var child = new Folder("Child");
            parent.AddChild(child);
            Assert.AreEqual("Parent/Child", child.Path);
        }

        [Test]
        public void AddChild_Asset_ResolvesAssetPath()
        {
            var parent = new Folder("Parent");
            var asset = new Asset { Name = "Script", ContentType = ".cs" };
            parent.AddChild(asset);
            Assert.AreEqual("Parent/Script", asset.Path);
        }

        [Test]
        public void AddChild_DeepHierarchy_ResolvesFullPath()
        {
            var root = new Folder("Root");
            var middle = new Folder("Middle");
            var leaf = new Asset { Name = "Script", ContentType = ".cs" };
            root.AddChild(middle);
            middle.AddChild(leaf);
            Assert.AreEqual("Root/Middle/Script", leaf.Path);
        }

        [Test]
        public void AddChild_IncreasesChildrenCount()
        {
            var parent = new Folder("Parent");
            parent.AddChild(new Folder("A"));
            parent.AddChild(new Folder("B"));
            Assert.AreEqual(2, parent.Children.Count);
        }

        [Test]
        public void AddChild_DuplicateFolderName_IsIgnored()
        {
            var parent = new Folder("Parent");
            parent.AddChild(new Folder("Child"));
            parent.AddChild(new Folder("Child"));
            Assert.AreEqual(1, parent.Children.Count);
        }

        [Test]
        public void AddChild_DuplicateAssetName_IsIgnored()
        {
            var parent = new Folder("Parent");
            parent.AddChild(new Asset { Name = "Script", ContentType = ".cs" });
            parent.AddChild(new Asset { Name = "Script", ContentType = ".cs" });
            Assert.AreEqual(1, parent.Children.Count);
        }

        [Test]
        public void AddChild_FolderAndAssetWithSameName_BothAdded()
        {
            // NodeEqualityComparer checks type, so Folder("X") != Asset{Name="X"}
            var parent = new Folder("Parent");
            parent.AddChild(new Folder("Shared"));
            parent.AddChild(new Asset { Name = "Shared", ContentType = ".cs" });
            Assert.AreEqual(2, parent.Children.Count);
        }

        [Test]
        public void TryGetChild_ExistingFolder_ReturnsTrueAndFolder()
        {
            var parent = new Folder("Parent");
            var child = new Folder("Child");
            parent.AddChild(child);

            var found = parent.TryGetChildFolder("Child", out var result);

            Assert.IsTrue(found);
            Assert.AreEqual(child, result);
        }

        [Test]
        public void TryGetChild_MissingName_ReturnsFalse()
        {
            var parent = new Folder("Parent");
            parent.AddChild(new Folder("Child"));

            var found = parent.TryGetChildFolder("Other", out var result);

            Assert.IsFalse(found);
            Assert.IsNull(result);
        }

        [Test]
        public void TryGetChild_EmptyFolder_ReturnsFalse()
        {
            var parent = new Folder("Parent");
            var found = parent.TryGetChildFolder("Anything", out var result);
            Assert.IsFalse(found);
            Assert.IsNull(result);
        }

        [Test]
        public void TryGetChild_NameExistsAsAssetNotFolder_ReturnsFalse()
        {
            var parent = new Folder("Parent");
            parent.AddChild(new Asset { Name = "Scripts", ContentType = ".cs" });

            var found = parent.TryGetChildFolder("Scripts", out var result);

            Assert.IsFalse(found);
            Assert.IsNull(result);
        }

        [Test]
        public void TryGetChild_MultipleChildren_ReturnsCorrectOne()
        {
            var parent = new Folder("Parent");
            var a = new Folder("A");
            var b = new Folder("B");
            var c = new Folder("C");
            parent.AddChild(a);
            parent.AddChild(b);
            parent.AddChild(c);

            parent.TryGetChildFolder("B", out var result);

            Assert.AreEqual(b, result);
        }

        [Test]
        public void GetMetrics_EmptyFolder_ReturnsZeroFileAndFolderCount()
        {
            var root = new Folder("Root");

            var metrics = root.GetMetrics();

            Assert.AreEqual(0, metrics.FileCount);
            Assert.AreEqual(0, metrics.FolderCount);
        }

        [Test]
        public void GetMetrics_SingleAssetChild_CountsOneFileZeroFolders()
        {
            var root = new Folder("Root");
            root.AddChild(new Asset { Name = "Script", ContentType = ".cs" });

            var metrics = root.GetMetrics();

            Assert.AreEqual(1, metrics.FileCount);
            Assert.AreEqual(0, metrics.FolderCount);
        }

        [Test]
        public void GetMetrics_SingleEmptyFolderChild_CountsZeroFilesOneFolder()
        {
            var root = new Folder("Root");
            root.AddChild(new Folder("Scripts"));

            var metrics = root.GetMetrics();

            Assert.AreEqual(0, metrics.FileCount);
            Assert.AreEqual(1, metrics.FolderCount);
        }

        [Test]
        public void GetMetrics_NestedFoldersWithAssets_CountsRecursively()
        {
            var root = new Folder("Root");
            var scripts = new Folder("Scripts");
            var utils = new Folder("Utils");
            root.AddChild(scripts);
            scripts.AddChild(utils);
            scripts.AddChild(new Asset { Name = "ScriptA", ContentType = ".cs" });
            utils.AddChild(new Asset { Name = "Helper", ContentType = ".cs" });

            var metrics = root.GetMetrics();

            Assert.AreEqual(2, metrics.FileCount);
            Assert.AreEqual(2, metrics.FolderCount);
        }

        [Test]
        public void GetMetrics_MultipleSiblingFoldersAndAssets_CountsAll()
        {
            var root = new Folder("Root");
            root.AddChild(new Asset { Name = "Readme", ContentType = ".md" });
            root.AddChild(new Folder("Scripts"));
            root.AddChild(new Folder("Textures"));

            var metrics = root.GetMetrics();

            Assert.AreEqual(1, metrics.FileCount);
            Assert.AreEqual(2, metrics.FolderCount);
        }
    }
}
