using System;
using System.Collections.Generic;

namespace BehavioralPatternsLab
{
    public class TextEditor
    {
        private TextDocument _document;
        private Stack<IDocumentMemento> _history;

        public TextEditor()
        {
            _document = new TextDocument("");
            _history = new Stack<IDocumentMemento>();
        }

        public void Write(string text)
        {
            _document.Content += text;
        }

        public void Print()
        {
            Console.WriteLine($"[Документ]: {_document.Content}");
        }

        public void Save()
        {
            _history.Push(_document.Save());
            Console.WriteLine("--- Стан збережено ---");
        }

        public void Undo()
        {
            if (_history.Count > 0)
            {
                var memento = _history.Pop();
                _document.Restore(memento);
                Console.WriteLine("--- Останню дію скасовано ---");
            }
            else
            {
                Console.WriteLine("--- Історія порожня, скасовувати нічого ---");
            }
        }
    }
}