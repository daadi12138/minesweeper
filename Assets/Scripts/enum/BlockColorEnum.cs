using UnityEngine;

namespace Enum
{
    public static class BlockColorEnum
    {
        public static readonly Color[] Colors =
        {
            new(0.8f, 0.2f, 0.2f, 0.8f), // 红色
            new(0.2f, 0.8f, 0.2f, 0.8f), // 绿色
            new(0.2f, 0.2f, 0.8f, 0.8f), // 蓝色
            new(0.8f, 0.8f, 0.2f, 0.8f), // 黄色
            new(0.8f, 0.2f, 0.8f, 0.8f), // 紫色
            new(0.2f, 0.8f, 0.8f, 0.8f) // 青色
        };

        /// <summary>
        ///     获取颜色，根据索引循环使用
        /// </summary>
        public static Color GetColorByLayer(int layer)
        {
            return Colors[layer % Colors.Length];
        }
    }
}