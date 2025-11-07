using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywdsoft.Model.Gateway
{
    /// <summary>
    /// 限流策略
    /// </summary>
    public class RateLimitPolicy
    {
        /// <summary>
        /// 策略ID
        /// </summary>
        public string PolicyId { get; set; }
        
        /// <summary>
        /// 映射ID
        /// </summary>
        public string MappingId { get; set; }
        
        /// <summary>
        /// 策略名称
        /// </summary>
        public string PolicyName { get; set; }
        
        /// <summary>
        /// 限流类型
        /// </summary>
        public RateLimitType LimitType { get; set; }
        
        /// <summary>
        /// 限制数量
        /// </summary>
        public int Limit { get; set; }
        
        /// <summary>
        /// 时间窗口（秒）
        /// </summary>
        public int Duration { get; set; }
        
        /// <summary>
        /// 突发限制
        /// </summary>
        public int? BurstLimit { get; set; }
        
        /// <summary>
        /// 是否启用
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
        /// 关联的API映射
        /// </summary>
        public virtual ApiMapping ApiMapping { get; set; }
    }
    
    /// <summary>
    /// 限流类型
    /// </summary>
    public enum RateLimitType
    {
        /// <summary>
        /// 固定窗口
        /// </summary>
        FixedWindow = 0,
        
        /// <summary>
        /// 滑动窗口
        /// </summary>
        SlidingWindow = 1,
        
        /// <summary>
        /// 令牌桶
        /// </summary>
        TokenBucket = 2,
        
        /// <summary>
        /// 漏桶
        /// </summary>
        LeakyBucket = 3
    }
}