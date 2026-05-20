namespace BehavioralPatternsLab
{
    public class TextDocument
    {
        private string _content;

        public TextDocument(string content)
        {
            _content = content;
        }

        public string Content
        {
            get => _content;
            set => _content = value;
        }

        public IDocumentMemento Save()
        {
            return new DocumentMemento(_content);
        }

        public void Restore(IDocumentMemento memento)
        {
            if (memento is DocumentMemento docMemento)
            {
                _content = docMemento.GetSavedContent();
            }
        }

        private class DocumentMemento : IDocumentMemento
        {
            private readonly string _savedContent;

            public DocumentMemento(string content)
            {
                _savedContent = content;
            }

            public string GetSavedContent()
            {
                return _savedContent;
            }
        }
    }
}