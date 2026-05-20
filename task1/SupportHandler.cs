namespace BehavioralPatternsLab
{
    public abstract class SupportHandler
    {
        protected SupportHandler _nextHandler;

        public SupportHandler SetNext(SupportHandler handler)
        {
            _nextHandler = handler;
            return handler;
        }

        public abstract bool Handle(string request);
    }
}