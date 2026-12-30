using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionTool
{
    /// <summary>
    /// 工具参数的几口类
    /// </summary>
    public interface IToolPara
    {
        string ToolName { get; set; }       // 工具名字
        string ToolParaReadRes { get; set; } // 工具参数读取结果
    }

    /// <summary>
    /// 工具参数的抽象基类（封装IToolPara的通用实现）
    /// </summary>
    public abstract class ToolParaBase : IToolPara
    {
        // 实现IToolPara的属性（自动属性，工具类可直接用）
        public string ToolName { get; set; } = string.Empty;
        public string ToolParaReadRes { get; set; } = string.Empty;
    }




}
