using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{

    /// <summary>
    /// 单作用气缸操作类
    /// </summary>
    public class OutPutCylOpe
    {
        public YKOutput OutPutO = null;  //气缸操作对象YKOutput

        public YKInput InputO = null;   //原点对象 YKInput
        public YKInput InputM = null;   //动点对象 YKInput

        public string InputOString = "缩回"; //原点动作
        public string InputMString = "伸出"; //动点动作

        public bool UseInputO = true;  //原点是否启用  //有些气缸没有原点或者没有动点
        public bool UseInputM = true;  //动点是否启用


        public TimeDelay OutputChekTimer = new TimeDelay();   //原点感应检查延时

        public OutPutCylOpe(YKOutput _OutPut, YKInput _InputO, YKInput _InputM, string _InputOString, string _InputMString, bool UseOinput = true, bool UseMinput = true)
        {
            OutPutO = _OutPut;
            InputO = _InputO;
            InputM = _InputM;
            InputOString = _InputOString;
            InputMString = _InputMString;

            UseInputO = UseOinput;
            UseInputM = UseMinput;
        }
        /// <summary>
        /// 检查气缸报警
        /// </summary>
        /// <param name="CheckCondition"></param>
        public void CheckCylAlarm(bool CheckCondition) {
            try {
                if (OutPutO == null) {
                    Logger.GetInstance().Error("气缸输出对象不存在");
                    return;

                }
                if (InputO == null || InputM == null) {
                    Logger.GetInstance().Error("气缸感应对象不存在");
                    return;

                }

                if (OutPutO.Value && InputO.Value == false) {
                    if (CheckCondition && OutputChekTimer.DelayMs(InputO.OverTime)) {
                        OutputChekTimer.ReSet();
                        string AlamrResutl = $"{InputO.Name}感应超时报警";
                        AlarmManager.AddAlarm(AlamrResutl, level: 1, source: OutPutO.Name);
                        Logger.GetInstance().Error(AlamrResutl);
                    }
                } else {
                    OutputChekTimer.ReSet();
                }

                if (!OutPutO.Value && InputM.Value == false) {
                    if (CheckCondition && OutputChekTimer.DelayMs(InputM.OverTime)) {
                        OutputChekTimer.ReSet();
                        string AlamrResutl = $"{InputM.Name}感应超时报警";
                        AlarmManager.AddAlarm(AlamrResutl, level: 1, source: OutPutO.Name);
                        Logger.GetInstance().Error(AlamrResutl);
                    }
                } else {
                    OutputChekTimer.ReSet();
                }

            } catch (Exception ex) {

                Logger.GetInstance().Error("", ex);
            }
        }
        /// <summary>
        /// 判断气缸是否在原点
        /// </summary>
        /// <param name="input">0为气缸动点 1为气缸原点</param>
        /// <returns></returns>
        public bool CheckCylinderStsO() {

            if (!InputM.Value && InputO.Value)
                return true;
            else return false;
        }
        /// <summary>
        /// 判断气缸是否在动点
        /// </summary>
        /// <returns></returns>
        public bool CheckCylinderStsM() {
            if (InputM.Value && !InputO.Value)
                return true;
            else return false;
        }
        public void SetOutPut(bool needon)
        {
            if (needon) 
            {
                Logic.SetOutPutOn(OutPutO);
            }else 
            {
                Logic.SetOutPutOff(OutPutO);
            }
        }
    }

    /// <summary>
    /// 双头气缸操作类
    /// </summary>
    public class DoubleOutPutCylOpe
    {
        public YKOutput OutPutO = null;  //气缸操作对象YKOutput
        public YKOutput OutPutM = null;  //气缸操作对象YKOutput

        public YKInput InputO = null;   //原点对象 YKInput
        public YKInput InputM = null;   //动点对象 YKInput

        public string InputOString = "缩回"; //原点动作
        public string InputMString = "伸出"; //动点动作


        public bool UseInputO = true;  //原点是否启用  //有些气缸没有原点或者没有动点
        public bool UseInputM = true;  //动点是否启用

        public TimeDelay OCylChekTimer = new TimeDelay();   //原点感应检查延时
        public TimeDelay MCylChekTimer = new TimeDelay();   //动点感应检查延时

        public DoubleOutPutCylOpe(YKOutput _OutPutO, YKOutput _OutPutM, YKInput _InputO, YKInput _InputM, string _InputOString, string _InputMString, bool UseOinput = true, bool UseMinput = true)
        {
            OutPutO = _OutPutO;
            OutPutM = _OutPutM;
            InputO = _InputO;
            InputM = _InputM;
            InputOString = _InputOString;
            InputMString = _InputMString;

            UseInputO = UseOinput;
            UseInputM = UseMinput;
        }

        /// <summary>
        /// 检查气缸报警
        /// </summary>
        /// <param name="CheckCondition"></param>
        public void CheckCylAlarm(bool CheckCondition)
        {
            try
            {
                if (OutPutO == null || OutPutM == null)
                {
                    Logger.GetInstance().Error("气缸输出对象不存在");
                    return;
                
                }
                if (InputO == null || InputM == null)
                {
                    Logger.GetInstance().Error("气缸感应对象不存在");
                    return;

                }

                if (OutPutO.Value && !OutPutM.Value && InputO.Value == false )
                {
                    if (CheckCondition && OCylChekTimer.DelayMs(InputO.OverTime))
                    {
                        OCylChekTimer.ReSet();
                        string AlamrResutl = $"{InputO.Name}感应超时报警";
                        AlarmManager.AddAlarm(AlamrResutl, level: 1, source: OutPutO.Name);
                        Logger.GetInstance().Error(AlamrResutl);
                    }
                }
                else
                {
                    OCylChekTimer.ReSet();
                }

                if (!OutPutO.Value && OutPutM.Value && InputM.Value == false)
                {
                    if (UseInputM == false)
                    {
                        MCylChekTimer.ReSet();
                        return;
                    }
                    if (CheckCondition && MCylChekTimer.DelayMs(InputM.OverTime))
                    {
                        MCylChekTimer.ReSet();
                        string AlamrResutl = $"{InputM.Name}感应超时报警";
                        AlarmManager.AddAlarm(AlamrResutl, level: 1, source: OutPutM.Name);
                        Logger.GetInstance().Error(AlamrResutl);
                    }
                }
                else
                {
                    MCylChekTimer.ReSet();
                }

            }
            catch (Exception ex)
            {

                Logger.GetInstance().Error("",ex);
            }
                    
           
        
        
        }
        /// <summary>
        /// 判断气缸是否在原点
        /// </summary>
        /// <param name="input">0为气缸动点 1为气缸原点</param>
        /// <returns></returns>
        public bool CheckCylinderStsO() {

            if (!InputM.Value && InputO.Value)
                return true;
            else return false;
        }
        /// <summary>
        /// 判断气缸是否在动点
        /// </summary>
        /// <returns></returns>
        public bool CheckCylinderStsM() {
            if (InputM.Value && !InputO.Value)
                return true;
            else return false;
        }
        public void CylMoveToM(bool needon)
        {
            if (needon)
            {
                Logic.SetOutPutOn(OutPutM);
                Logic.SetOutPutOff(OutPutO);
            }
            else
            {
                Logic.SetOutPutOn(OutPutO);
                Logic.SetOutPutOff(OutPutM);
            }
        }
    }











}
