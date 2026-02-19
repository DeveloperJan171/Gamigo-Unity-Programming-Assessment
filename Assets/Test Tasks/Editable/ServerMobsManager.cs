using TestTask.NonEditable;
using UnityEngine;

namespace TestTask.Editable
{
    public class ServerMobsManager
    {
        public static ServerMobsManager Instance { get; private set; }
        public MonsterData MonsterData { get; private set; }

        public ServerMobsManager()
        {
            Instance = this;
            SpawnMonster();
        }

        public MonsterData SpawnMonster()
        {
            if (MonsterData != null) MonsterData.MonsterDeath -= OnMonsterDied;

            var monsterId = Random.Range(1, 1000);
            var monsterType = MonsterNameExtensions.MonsterTypeFromId(monsterId);
            var monsterMaxHealth = Random.Range(100, 201);

            MonsterData = new MonsterData(monsterId, monsterType, monsterMaxHealth, monsterMaxHealth);
            MonsterData.MonsterDeath += OnMonsterDied;

            return MonsterData;
        }

        public void ApplyDamage(int targetId, float damage)
        {
            if (MonsterData != null && MonsterData.MonsterId == targetId)
            {
                MonsterData.TakeDamage(damage);
                if (MonsterData.MonsterCurrentHealth > 0)
                {
                    ServerPacketsHandler.SendMonsterToClient(MonsterData);
                }
            }
        }

        private void OnMonsterDied()
        {
            MonsterData.MonsterDeath -= OnMonsterDied;
            SpawnMonster();
            // Automatically sync the new monster
            ServerPacketsHandler.SendMonsterToClient(MonsterData);
        }
    }
}