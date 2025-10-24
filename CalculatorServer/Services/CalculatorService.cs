using Grpc.Core;
using Shared;
using System.Linq;

namespace CalculatorServer.Services;

public class CalculatorService : CalculatorServer.CalculatorService.CalculatorServiceBase
{
    private readonly VectorClock _vectorClock;
    private readonly ILogger<CalculatorService> _logger;
    private readonly Random _random = new();
    private readonly string _serverId;

    public CalculatorService(ILogger<CalculatorService> logger, ServerConfig config)
    {
        _logger = logger;
        _serverId = config.ServerId;
        _vectorClock = new VectorClock(config.ServerId);
        
        Console.WriteLine($"[{_serverId}] CalculatorService initialized with VectorClock");
    }

    private bool SimulateError()
    {
        return _random.Next(1, 5) == 1;
    }

    private string ClockToString(Dictionary<string, int> clock)
    {
        return "{" + string.Join(", ", clock.OrderBy(kvp => kvp.Key).Select(kvp => $"{kvp.Key}:{kvp.Value}")) + "}";
    }

    public override async Task<CalculationResponse> Square(CalculationRequest request, ServerCallContext context)
    {
        Console.WriteLine($"\n[{_serverId}][Square] Received: {request.Number}");
        Console.WriteLine($"[{_serverId}][Square] Incoming clock: {ClockToString(request.VectorClock.ToDictionary(kvp => kvp.Key, kvp => kvp.Value))}");

        try
        {
            _vectorClock.Merge(request.VectorClock.ToDictionary(kvp => kvp.Key, kvp => kvp.Value));
            Console.WriteLine($"[{_serverId}][Square] After merge: {ClockToString(_vectorClock.GetClockCopy())}");

            _vectorClock.Increment();
            Console.WriteLine($"[{_serverId}][Square] After increment: {ClockToString(_vectorClock.GetClockCopy())}");

            int delay = _random.Next(2000, 5001);
            Console.WriteLine($"[{_serverId}][Square] Processing ({delay}ms delay)...");
            await Task.Delay(delay);

            if (request.Number < 0)
            {
                Console.WriteLine($"[{_serverId}][Square] ⚠ ERROR: Negative number - Rolling back clock");
                _vectorClock.Rollback();
                
                var errorResponse = new CalculationResponse
                {
                    Result = 0,
                    IsSuccess = false,
                    Message = "Error: Negative numbers are not allowed"
                };
                foreach (var kvp in _vectorClock.GetClockCopy())
                {
                    errorResponse.UpdatedClock.Add(kvp.Key, kvp.Value);
                }
                return errorResponse;
            }

            if (SimulateError())
            {
                Console.WriteLine($"[{_serverId}][Square] ⚠ ERROR SIMULATED - Rolling back clock");
                _vectorClock.Rollback();
                
                var errorResponse = new CalculationResponse
                {
                    Result = 0,
                    IsSuccess = false,
                    Message = "Error: Random server failure occurred"
                };
                foreach (var kvp in _vectorClock.GetClockCopy())
                {
                    errorResponse.UpdatedClock.Add(kvp.Key, kvp.Value);
                }
                return errorResponse;
            }

            int result = request.Number * request.Number;
            Console.WriteLine($"[{_serverId}][Square] ✓ Result: {request.Number}² = {result}");
            Console.WriteLine($"[{_serverId}][Square] Final clock: {ClockToString(_vectorClock.GetClockCopy())}");

            var response = new CalculationResponse
            {
                Result = result,
                IsSuccess = true,
                Message = "Success"
            };

            foreach (var kvp in _vectorClock.GetClockCopy())
            {
                response.UpdatedClock.Add(kvp.Key, kvp.Value);
            }

            return response;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{_serverId}][Square] Exception: {ex.Message}");
            _vectorClock.Rollback();
            
            var errorResponse = new CalculationResponse
            {
                Result = 0,
                IsSuccess = false,
                Message = $"Error: {ex.Message}"
            };
            foreach (var kvp in _vectorClock.GetClockCopy())
            {
                errorResponse.UpdatedClock.Add(kvp.Key, kvp.Value);
            }
            return errorResponse;
        }
    }

    public override async Task<CalculationResponse> Cube(CalculationRequest request, ServerCallContext context)
    {
        Console.WriteLine($"\n[{_serverId}][Cube] Received: {request.Number}");
        Console.WriteLine($"[{_serverId}][Cube] Incoming clock: {ClockToString(request.VectorClock.ToDictionary(kvp => kvp.Key, kvp => kvp.Value))}");
        
        try
        {
            _vectorClock.Merge(request.VectorClock.ToDictionary(kvp => kvp.Key, kvp => kvp.Value));
            Console.WriteLine($"[{_serverId}][Cube] After merge: {ClockToString(_vectorClock.GetClockCopy())}");
            
            _vectorClock.Increment();
            Console.WriteLine($"[{_serverId}][Cube] After increment: {ClockToString(_vectorClock.GetClockCopy())}");
            
            int delay = _random.Next(2000, 5001);
            Console.WriteLine($"[{_serverId}][Cube] Processing ({delay}ms delay)...");
            await Task.Delay(delay);
            
            if (request.Number < 0)
            {
                Console.WriteLine($"[{_serverId}][Cube] ⚠ ERROR: Negative number - Rolling back clock");
                _vectorClock.Rollback();
                
                var errorResponse = new CalculationResponse
                {
                    Result = 0,
                    IsSuccess = false,
                    Message = "Error: Negative numbers are not allowed"
                };
                foreach (var kvp in _vectorClock.GetClockCopy())
                {
                    errorResponse.UpdatedClock.Add(kvp.Key, kvp.Value);
                }
                return errorResponse;
            }
            
            if (SimulateError())
            {
                Console.WriteLine($"[{_serverId}][Cube] ⚠ ERROR SIMULATED - Rolling back clock");
                _vectorClock.Rollback();
                
                var errorResponse = new CalculationResponse
                {
                    Result = 0,
                    IsSuccess = false,
                    Message = "Error: Random server failure occurred"
                };
                foreach (var kvp in _vectorClock.GetClockCopy())
                {
                    errorResponse.UpdatedClock.Add(kvp.Key, kvp.Value);
                }
                return errorResponse;
            }
            
            int result = request.Number * request.Number * request.Number;
            Console.WriteLine($"[{_serverId}][Cube] ✓ Result: {request.Number}³ = {result}");
            Console.WriteLine($"[{_serverId}][Cube] Final clock: {ClockToString(_vectorClock.GetClockCopy())}");
            
            var response = new CalculationResponse
            {
                Result = result,
                IsSuccess = true,
                Message = "Success"
            };
            
            foreach (var kvp in _vectorClock.GetClockCopy())
            {
                response.UpdatedClock.Add(kvp.Key, kvp.Value);
            }
            
            return response;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{_serverId}][Cube] Exception: {ex.Message}");
            _vectorClock.Rollback();
            
            var errorResponse = new CalculationResponse
            {
                Result = 0,
                IsSuccess = false,
                Message = $"Error: {ex.Message}"
            };
            foreach (var kvp in _vectorClock.GetClockCopy())
            {
                errorResponse.UpdatedClock.Add(kvp.Key, kvp.Value);
            }
            return errorResponse;
        }
    }

    public override async Task<CalculationResponse> SlowMultiply(MultiplyRequest request, ServerCallContext context)
    {
        Console.WriteLine($"\n[{_serverId}][SlowMultiply] Received: {request.Number1} × {request.Number2}");
        Console.WriteLine($"[{_serverId}][SlowMultiply] Incoming clock: {ClockToString(request.VectorClock.ToDictionary(kvp => kvp.Key, kvp => kvp.Value))}");

        try
        {
            _vectorClock.Merge(request.VectorClock.ToDictionary(kvp => kvp.Key, kvp => kvp.Value));
            Console.WriteLine($"[{_serverId}][SlowMultiply] After merge: {ClockToString(_vectorClock.GetClockCopy())}");

            _vectorClock.Increment();
            Console.WriteLine($"[{_serverId}][SlowMultiply] After increment: {ClockToString(_vectorClock.GetClockCopy())}");

            if (request.Number1 < 0 || request.Number2 < 0)
            {
                Console.WriteLine($"[{_serverId}][SlowMultiply] ⚠ ERROR: Negative number(s) - Rolling back clock");
                _vectorClock.Rollback();
                
                var errorResponse = new CalculationResponse
                {
                    Result = 0,
                    IsSuccess = false,
                    Message = "SlowMultiply failed: Negative numbers are not allowed"
                };
                foreach (var kvp in _vectorClock.GetClockCopy())
                {
                    errorResponse.UpdatedClock.Add(kvp.Key, kvp.Value);
                }
                return errorResponse;
            }

            if (SimulateError())
            {
                Console.WriteLine($"[{_serverId}][SlowMultiply] ⚠ ERROR SIMULATED - Rolling back clock");
                _vectorClock.Rollback();
                
                var errorResponse = new CalculationResponse
                {
                    Result = 0,
                    IsSuccess = false,
                    Message = "SlowMultiply failed: Random server failure occurred"
                };
                foreach (var kvp in _vectorClock.GetClockCopy())
                {
                    errorResponse.UpdatedClock.Add(kvp.Key, kvp.Value);
                }
                return errorResponse;
            }

            Console.WriteLine($"[{_serverId}][SlowMultiply] Processing (5000ms delay)...");
            await Task.Delay(5000);

            int result = request.Number1 * request.Number2;
            Console.WriteLine($"[{_serverId}][SlowMultiply] ✓ Result: {request.Number1} × {request.Number2} = {result}");
            Console.WriteLine($"[{_serverId}][SlowMultiply] Final clock: {ClockToString(_vectorClock.GetClockCopy())}");

            var response = new CalculationResponse
            {
                Result = result,
                IsSuccess = true,
                Message = "SlowMultiply completed successfully"
            };

            foreach (var kvp in _vectorClock.GetClockCopy())
            {
                response.UpdatedClock.Add(kvp.Key, kvp.Value);
            }

            return response;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{_serverId}][SlowMultiply] Exception: {ex.Message}");
            _vectorClock.Rollback();
            
            var errorResponse = new CalculationResponse
            {
                Result = 0,
                IsSuccess = false,
                Message = $"SlowMultiply exception: {ex.Message}"
            };
            foreach (var kvp in _vectorClock.GetClockCopy())
            {
                errorResponse.UpdatedClock.Add(kvp.Key, kvp.Value);
            }
            return errorResponse;
        }
    }
}