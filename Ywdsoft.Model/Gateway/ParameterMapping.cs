using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywdsoft.Model.Gateway
{
    /// <summary>
    /// 参数映射配置
    /// </summary>
    public class ParameterMapping
    {
        /// <summary>
        /// 参数映射ID
        /// </summary>
        public string ParamMappingId { get; set; }
        
        /// <summary>
        /// 映射ID
        /// </summary>
        public string MappingId { get; set; }
        
        /// <summary>
        /// 本地参数名
        /// </summary>
        public string LocalParamName { get; set; }
        
        /// <summary>
        /// 第三方参数名
        /// </summary>
        public string ThirdPartyParamName { get; set; }
        
        /// <summary>
        /// 参数位置
        /// </summary>
        public ParamPosition Position { get; set; }
        
        /// <summary>
        /// 参数类型
        /// </summary>
        public string ParamType { get; set; }
        
        /// <summary>
        /// 转换规则
        /// </summary>
        public string ConvertRule { get; set; }
        
        /// <summary>
        /// 默认值
        /// </summary>
        public string DefaultValue { get; set; }
        
        /// <summary>
        /// 是否必填
        /// </summary>
        public bool IsRequired { get; set; }
        
        /// <summary>
        /// 排序
        /// </summary>
        public int SortOrder { get; set; }
        
        /// <summary>
        /// 关联的API映射
        /// </summary>
        public virtual ApiMapping ApiMapping { get; set; }
    }
    
    /// <summary>
    /// 参数位置
    /// </summary>
    public enum ParamPosition
    {
        /// <summary>
        /// URL路径
        /// </summary>
        Path = 0,
        
        /// <summary>
        /// 查询字符串
        /// </summary>
        Query = 1,
        
        /// <summary>
        /// 请求体
        /// </summary>
        Body = 2,
        
        /// <summary>
        /// 请求头
        /// </summary>
        Header = 3,
        
        /// <summary>
        /// Cookie
        /// </summary>
        Cookie = 4
    }
}