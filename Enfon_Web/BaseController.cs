using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Enfon_Web
{
    public abstract class BaseController<T> : Controller
    {
        /// <summary>
        /// 主页面
        /// </summary>
        /// <returns></returns>
        public abstract Task<IActionResult> Index();
        
        /// <summary>
        /// 子页面
        /// </summary>
        /// <returns></returns>
        public abstract Task<IActionResult> IndexDetail(string Id);

        /// <summary>
        /// 查询方法
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_params"></param>
        /// <returns></returns>
        public abstract IActionResult Query(T pagemodel);

        /// <summary>
        /// 添加方法
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_params"></param>
        /// <returns></returns>
        public abstract IActionResult Add(T model);

        /// <summary>
        /// 编辑方法
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_params"></param>
        /// <returns></returns>
        public abstract IActionResult Edit(T model);

        /// <summary>
        /// 删除方法
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public abstract IActionResult Delete(T model);

        /// <summary>
        /// 确认虚方法
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public virtual IActionResult Affirm(T model)
        {
            return null;
        }


        /// <summary>
        /// 取消虚方法
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public virtual IActionResult Cancel(T model)
        {
            return null;
        }

        /// <summary>
        /// 完成虚方法
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public virtual IActionResult Finish(T model)
        {
            return null;
        }
    }
}
