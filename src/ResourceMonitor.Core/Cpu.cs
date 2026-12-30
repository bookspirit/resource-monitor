using System.ComponentModel;
namespace ResourceMonitor.Core
{
    /// <summary>
    /// CPU模型类
    /// </summary>
    public class Cpu:INotifyPropertyChanged
    {

        /// <summary>
        /// Logical processor count.
        /// </summary>
        public int CoreCount { get; set; }

        /// <summary>
        /// Physical core count.
        /// </summary>
        public int PhysicalCoreCount { get; set; }

        /// <summary>
        /// Logical processor count.
        /// </summary>
        public int LogicalProcessorCount { get; set; }

        /// <summary>
        /// CPU型号
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// CPU主频
        /// </summary>
        public uint Frequency { get; set; }

        /// <summary>
        /// CPU使用率
        /// </summary>
        private float _useRatio;
        public float UseRatio  
        {  
            set  
            {  
                _useRatio = value;  
                if (PropertyChanged != null)//有改变  
                {  
                    PropertyChanged(this, new PropertyChangedEventArgs("UseRatio"));//对Name进行监听  
                }  
            }  
            get  
            {  
                return _useRatio;  
            }  
        } 

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
