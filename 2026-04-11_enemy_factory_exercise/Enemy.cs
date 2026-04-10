using System;
using System.Collections.Generic;
using System.Text;

namespace _2026_04_11_enemy_factory_exercise
{
    internal class Enemy
    {
        public EnemyType Type { get; set; }
        public string Name { get; set; }
        public int Health { get; set; }
        public int Damage { get; set; }

        public Enemy(EnemyType type, string name, int health, int damage)
        {
            Type = type;
            Name = name;
            Health = health;
            Damage = damage;
        }
    }
}
