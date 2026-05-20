using System;

namespace BehavioralPatternsLab
{
    public class FileSystemImageLoadingStrategy : IImageLoadingStrategy
    {
        public void Load(string href)
        {
            Console.WriteLine($"Завантаження зображення з локальної файлової системи: {href}");
        }
    }
}