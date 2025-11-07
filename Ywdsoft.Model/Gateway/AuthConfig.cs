using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywdsoft.Model.Gateway
{
    /// <summary>
    /// 身份认证配置
    /// </summary>
    public class AuthConfig
    {
        /// <summary>
        /// 认证ID
        /// </summary>
        public string AuthId { get; set; }
        
        /// <summary>
        /// 映射ID
        /// </summary>
        public string MappingId { get; set; }
        
        /// <summary>
        /// 认证类型
        /// </summary>
        public AuthType AuthType { get; set; }
        
        /// <summary>
        /// 认证参数配置
        /// </summary>
        public string AuthParams { get; set; }
        
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnabled { get; set; }
        
        /// <summary>
        /// 关联的API映射
        /// </summary>
        public virtual ApiMapping ApiMapping { get; set; }
    }
    
    /// <summary>
    /// 认证类型
    /// </summary>
    public enum AuthType
    {
        /// <summary>
        /// 无认证
        /// </summary>
        None = 0,
        
        /// <summary>
        /// API密钥认证
        /// </summary>
        ApiKey = 1,
        
        /// <summary>
        /// 基本认证
        /// </summary>
        Basic = 2,
        
        /// <summary>
        /// OAuth2.0认证
        /// </summary>
        OAuth2 = 3,
        
        /// <summary>
        /// JWT认证
        /// </summary>
        JWT = 4,
        
        /// <summary>
        /// 自定义认证
        /// </summary>
        Custom = 5
    }
}