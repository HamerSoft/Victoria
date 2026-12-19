namespace HamerSoft.Victoria.Core.Extractor.Nodes
{
    /// <summary>
    /// Aggregated counts describing a node's subtree
    /// </summary>
    public readonly struct NodeMetrics
    {
        /// <summary>
        /// Number of files (assets) in the subtree
        /// </summary>
        public int FileCount { get; }

        /// <summary>
        /// Number of folders in the subtree
        /// </summary>
        public int FolderCount { get; }

        public NodeMetrics(int fileCount, int folderCount)
        {
            FileCount = fileCount;
            FolderCount = folderCount;
        }
    }
}
