using TestTask.NonEditable;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace TestTask.Editable
{
    public class ServerMobsManager
    {
        public static ServerMobsManager Instance { get; private set; }
        public MonsterData MonsterData { get; private set; }

        // use a list of ints to track the 5 monster types safely
        private List<int> _typePool = new List<int>();

        public ServerMobsManager()
        {
            Instance = this;
            SpawnMonster();
        }

        public MonsterData SpawnMonster()
        {
            // Unsubscribe from the old monster if it exists
            if (MonsterData != null) MonsterData.MonsterDeath -= OnMonsterDied;

            // REFILL LOGIC: If the bag is empty, refill and shuffle
            if (_typePool.Count == 0)
            {
                // Remember what the last monster was to prevent a "Border Repeat"
                int lastTypeIndex = MonsterData != null ? (int)MonsterData.MonsterType : -1;

                _typePool = new List<int> { 0, 1, 2, 3, 4 };

                // Fisher-Yates Shuffle
                for (int i = _typePool.Count - 1; i > 0; i--)
                {
                    int rnd = Random.Range(0, i + 1);
                    int temp = _typePool[i];
                    _typePool[i] = _typePool[rnd];
                    _typePool[rnd] = temp;
                }

                // If the first monster of the new set is the same
                // as the last monster of the previous set, move it to the back.
                if (_typePool[0] == lastTypeIndex)
                {
                    int duplicate = _typePool[0];
                    _typePool.RemoveAt(0);
                    _typePool.Add(duplicate);
                }
            }

            // Pick the next type from the shuffled pool
            int selectedIndex = _typePool[0];
            _typePool.RemoveAt(0);

            // Cast to MonsterNames
            MonsterNames selectedMonsterName = (MonsterNames)selectedIndex;

            var monsterId = Random.Range(1, 10000);
            var monsterMaxHealth = Random.Range(100, 201);

            // Create the authoritative server data
            MonsterData = new MonsterData(monsterId, selectedMonsterName, monsterMaxHealth, monsterMaxHealth);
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
                    // Sync health updates to client
                    ServerPacketsHandler.SendMonsterToClient(MonsterData);
                }
            }
        }

        private void OnMonsterDied()
        {
            MonsterData.MonsterDeath -= OnMonsterDied;
            SpawnMonster();
            // Push the new monster to all clients immediately
            ServerPacketsHandler.SendMonsterToClient(MonsterData);
        }
    }
}