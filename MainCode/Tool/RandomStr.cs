using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/// <summary>
/// 该类自动生成固定长度的字符串
/// </summary>
namespace Tool
{
    public static class RandomStrUtil
    {
        // 去掉 0 O 1 I
        private static readonly char[] _pool = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ".ToCharArray();
        private static readonly Random _rand = new Random();

        /// <summary>
        /// 生成固定长度随机串
        /// </summary>
        /// <param name="fixedLength">固定长度，如8、10、12</param>
        public static string GetFixedLenCode(int fixedLength)
        {
            var sb = new StringBuilder(fixedLength);
            for (int i = 0; i < fixedLength; i++)
            {
                sb.Append(_pool[_rand.Next(_pool.Length)]);
            }
            return sb.ToString();
        }
    }
}
