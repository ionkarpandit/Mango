using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mango.CouponAPI.Models;
using Mango.CouponAPI.Data;
using Mango.Services.Shared.Models;
using AutoMapper;
using Microsoft.AspNetCore.Identity.UI.Services;
using Mango.CouponAPI.Models.Dto;

[Route("api/coupons")]
[ApiController]
public class CouponsAPIController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private ResponseDto _response;
    private IMapper _mapper;
    public CouponsAPIController(ApplicationDbContext context, IMapper mapper)
    {
        _db = context;
        _mapper = mapper;
        _response = new ResponseDto();
    }

    // GET: api/Coupon
    [HttpGet]
    public async Task<ActionResult<ResponseDto>> GetAllCoupon()
    {
        try
        {
            IEnumerable<Coupon> couponList = await _db.Coupons.ToListAsync();
            _response.Result = _mapper.Map<IEnumerable<CouponDto>>(couponList);
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }

        if(!_response.IsSuccess) return BadRequest(_response);
        else return Ok(_response);
    }

    // GET: api/Coupon/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Coupon>> GetCouponById(int id)
    {
        try
        {
            var obj = await _db.Coupons.FindAsync(id);
            _response.Result = _mapper.Map<CouponDto>(obj);
            if(obj == null)
            {
                return NotFound(_response);
            }
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }

        if (!_response.IsSuccess) return BadRequest(_response);
        else return Ok(_response);        
    }

    // GET: api/Coupon/5
    [HttpGet("GetByCode/{code}")]
    public async Task<ActionResult<Coupon>> GetCouponByCode(string code)
    {
        try
        {
            var obj = await _db.Coupons.FirstOrDefaultAsync(c => c.CouponCode.ToLower() == code.ToLower());
            _response.Result = _mapper.Map<CouponDto>(obj);
            if (obj == null)
            {
                return NotFound(_response);
            }
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }

        if (!_response.IsSuccess) return BadRequest(_response);
        else return Ok(_response);
    }

    // PUT: api/Coupon/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut]
    public async Task<IActionResult> UpdateCoupon([FromBody] CouponDto couponDto)
    {
        try
        {
            Coupon obj = _mapper.Map<Coupon>(couponDto);
            if(obj.CouponId == 0)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = "CouponId is required for update.";
                return BadRequest(_response);
            }
            _db.Coupons.Update(obj);
            await _db.SaveChangesAsync();
            _response.Result = _mapper.Map<CouponDto>(obj);
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }

        if (!_response.IsSuccess) return BadRequest(_response);
        else return Ok(_response);
    }

    // POST: api/Coupon
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Coupon>> CreateCoupon([FromBody] CouponDto couponDto)
    {
        try
        {
            if(couponDto.CouponId > 0)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = "CouponId must be empty for creating a coupon.";
                return BadRequest(_response);
            }
            Coupon obj = _mapper.Map<Coupon>(couponDto);
            _db.Coupons.Add(obj);
            await _db.SaveChangesAsync();
            _response.Result = _mapper.Map<CouponDto>(obj);
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }

        if (!_response.IsSuccess) return BadRequest(_response);
        else return Ok(_response);
    }

    // DELETE: api/Coupon/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCoupon(int id)
    {
        try
        {
            var coupon = await _db.Coupons.FindAsync(id);
            if(coupon == null)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = "Coupon not found.";
                return NotFound(_response);
            }
            _db.Coupons.Remove(coupon);
            await _db.SaveChangesAsync();

        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }

        if (!_response.IsSuccess) return BadRequest(_response);
        else return Ok(_response);
    }
}