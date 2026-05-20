namespace BehavioralPatternsLab
{
    public class LightImageNode : LightNode
    {
        private string _href;
        private IImageLoadingStrategy _loadingStrategy;

        public LightImageNode(string href)
        {
            _href = href;
            
            if (href.StartsWith("http://") || href.StartsWith("https://"))
            {
                _loadingStrategy = new NetworkImageLoadingStrategy();
            }
            else
            {
                _loadingStrategy = new FileSystemImageLoadingStrategy();
            }
        }

        public void Load()
        {
            _loadingStrategy.Load(_href);
        }

        public override string OuterHTML => $"<img src=\"{_href}\" />";
        public override string InnerHTML => string.Empty;
    }
}