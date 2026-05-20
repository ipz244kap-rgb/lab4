using System;

namespace BehavioralPatternsLab
{
    public class NetworkImageLoadingStrategy : IImageLoadingStrategy
    {
        public void Load(string href)
        {
            Console.WriteLine($"Завантаження зображення з мережі Інтернет: {href}");
        }
    }
}