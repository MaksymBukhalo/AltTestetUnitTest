using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tennis
{
    public class BallSpawnPoint : MonoBehaviour
    {
        [SerializeField] private float _levelMultiplier = 1;
        [SerializeField] private DirectionTransform[] _directions = null;
        [SerializeField] private int _id;
        [SerializeField] private SideType _sideType;

        public float LevelMultiplier => _levelMultiplier;

        public DirectionTransform GetDirection(int index)
        {
            return _directions[index];
        }

        public int GetID()
        {
            return _id;
        }

        public int GetSideType()
        {
            return (int)_sideType;
        }
    }
    public enum SideType
    {
        Left,
        Right
    }
}
