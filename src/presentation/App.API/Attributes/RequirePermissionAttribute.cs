using App.API.Filter;
using App.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Linq;

namespace App.API.Attributes
{
    /// <summary>
    /// Permission-based authorization attribute.
    /// Validates authentication and checks if user has required permission claim.
    /// Returns standardized ServiceResult responses.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequirePermissionAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        private readonly string _permission;

        public RequirePermissionAttribute(string permission)
        {
            _permission = permission;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            // Authentication check
            if (!user.Identity?.IsAuthenticated ?? true)
            {
                var result = ServiceResult.Fail("Yetkisiz erişim. Lütfen giriş yapınız.");
                context.Result = new UnauthorizedObjectResult(result);
                return;
            }

            // Permission check
            var permissions = user.FindAll("permission").Select(c => c.Value).ToList();

            if (!permissions.Contains(_permission))
            {
                var result = ServiceResult.Fail($"Bu işlem için '{_permission}' yetkisi gereklidir.");
                context.Result = new ForbiddenObjectResult(result);
            }
        }
    }
}
