namespace piedteam_net1_2_hocmienphi.service.AuthService;

public interface IService
{
    Task <Response.RegisterResponse> Register(Request.RegisterRequest request);
    
    Task<Response.LoginResponse> Login(Request.LoginRequest request);
}
