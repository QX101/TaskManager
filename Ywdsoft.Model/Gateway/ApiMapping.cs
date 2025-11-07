using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywdsoft.Model.Gateway
{
    /// <summary>
    /// API映射配置
    /// </summary>
    public class ApiMapping
    {
        /// <summary>
        /// 映射ID
        /// </summary>
        public string MappingId { get; set; }
        
        /// <summary>
        /// 本地API路径
        /// </summary>
        public string LocalPath { get; set; }
        
        /// <summary>
        /// 第三方API路径
        /// </summary>
        public string ThirdPartyPath { get; set; }
        
        /// <summary>
        /// HTTP方法
        /// </summary>
        public string HttpMethod { get; set; }
        
        /// <summary>
        /// 映射名称
        /// </summary>
        public string MappingName { get; set; }
        
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// 状态
        /// </summary>
        public bool IsEnabled { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        
        /// <summary>
        /// 参数转换配置
        /// </summary>
        public virtual List<ParameterMapping> ParameterMappings { get; set; }
        
        /// <summary>
        /// 身份认证配置
        /// </summary>
        public virtual AuthConfig AuthConfig { get; set; }
        
        /// <summary>
        /// 限流策略
        /// </summary>
        public virtual RateLimitPolicy RateLimitPolicy { get; set; }
    }
}