using System;
using System.Collections.Generic;
using System.Text;

namespace _2026_04_11_enemy_factory_exercise
{
    internal class EnemyFactory
    {
        private static EnemyFactory _instance;
        public static EnemyFactory Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new EnemyFactory();
                return _instance;
            }
        }

        private EnemyFactory() { }

        public Enemy CreateEnemy(EnemyType type)
        {
            return type switch
            {
                EnemyType.Goblin => CreateGoblin(),
                EnemyType.Orc => CreateOrc(),
                EnemyType.Skeleton => CreateSkeleton(),
            };
        }

        private Enemy CreateGoblin() => new Enemy(EnemyType.Goblin, "Goblin", health: 10, damage: 3);

        private Enemy CreateOrc() => new Enemy(EnemyType.Orc, "Orc", health: 20, damage: 10);

        private Enemy CreateSkeleton() => new Enemy(EnemyType.Skeleton, "Skeleton", health: 15, damage: 5);
    }

    public enum EnemyType
    {
        Goblin,
        Orc, 
        Skeleton
    }
}
