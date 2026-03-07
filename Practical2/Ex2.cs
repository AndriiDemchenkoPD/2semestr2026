//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Practical2
//{
//    public interface IObserver
//    {
//        void Update(int damage, int currentHP);
//    }

//    public class Player
//    {
//        public event Action<int, int>? Damaged;

//        public int HP { get; private set; }

//        public Player(int initialHP)
//        {
//            HP = initialHP;
//        }

//        public void TakeDamage(int damage)
//        {
//            HP -= damage;
//            if (HP < 0) HP = 0;
//            Console.WriteLine($"[Player] отримав {damage} damage, поточне HP: {HP}");
//            OnDamaged(damage, HP);
//        }

//        protected virtual void OnDamaged(int damage, int currentHP)
//        {
//            Damaged?.Invoke(damage, currentHP);
//        }
//    }

//    public class UIHealthBar : IObserver
//    {
//        public void Update(int damage, int currentHP)
//        {
//            Console.WriteLine($"[UIHealthBar] Оновлено HP: {currentHP}");
//        }
//    }

//    public class SoundSystem : IObserver
//    {
//        public void Update(int damage, int currentHP)
//        {
//            Console.WriteLine("[SoundSystem] Відтворюється звук отримання урону.");
//            if (currentHP <= 20)
//                Console.WriteLine("[SoundSystem] Відтворюється звук критичного стану!");

//        }

//    }

//    public class GameLogger : IObserver
//    {
//        public void Update(int damage, int currentHP)
//        {
//            Console.WriteLine($"[GameLogger] Лог: Гравець отримав {damage} damage, поточне HP: {currentHP}");
//        }
//    }

//    public class AchievementSystem : IObserver
//    {
//        public void Update(int damage, int currentHP)
//        {
//            if (currentHP <= 50 && currentHP > 0)
//                Console.WriteLine("[AchievementSystem] Досягнення: Half Health!");
//            else if (currentHP <= 0)
//                Console.WriteLine("[AchievementSystem] Досягнення: First Death!");
//        }
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            var player = new Player(100);

//            var ui = new UIHealthBar();
//            var sound = new SoundSystem();
//            var achievement = new AchievementSystem();
//            var logger = new GameLogger();

//            player.Damaged += ui.Update;
//            player.Damaged += sound.Update;
//            player.Damaged += achievement.Update;
//            player.Damaged += logger.Update;

//            int[] damages = { 10, 30, 25, 20, 15 };

//            foreach (var dmg in damages)
//            {
//                player.TakeDamage(dmg);
//            }

//        }
//    }
//}
