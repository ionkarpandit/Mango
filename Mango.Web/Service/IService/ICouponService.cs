using Mango.Web.Models;

namespace Mango.Web.Service.IService
{
    public interface ICouponService
    {
        Task<ResponseDto?> GetAllCouponsAsync<T>();
        Task<ResponseDto?> GetCouponByIdAsync<T>(int id);
        Task<ResponseDto?> GetCouponByCodeAsync<T>(string code);
        Task<ResponseDto?> CreateCouponAsync<T>(CouponDto couponDto);
        Task<ResponseDto?> UpdateCouponAsync<T>(CouponDto couponDto);
        Task<ResponseDto?> DeleteCouponAsync<T>(int id);
    }
}
