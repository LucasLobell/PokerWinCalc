using Poker.Api.Dtos.Requests;
using Poker.Api.Dtos.Responses;
using Poker.Api.Mappers;
using Poker.Engine;
using Poker.Api.Endpoints.Handlers;

namespace Poker.Api.Endpoints
{
    public class Endpoints
    {
        public Endpoints(WebApplication app, Handler handler)
        {
            app.MapPost("/api/equity", (EquityRequestDto request, EquityCalculator calculator) =>
            {
                var validationError = handler.ValidateRequest(request);

                if (validationError is not null)
                    return Results.BadRequest(new { error = validationError });

                try
                {
                    var engineRequest = EquityMapper.ToEngineRequest(request);

                    var result = calculator.Calculate(
                        engineRequest,
                        request.Simulations
                    );

                    var response = new EquityResponseDto(
                        result.Players.Select(player => new PlayerEquityDto(
                            player.Hand.Cards.Select(handler.FormatCard).ToArray(),
                            player.WinPercentage,
                            player.TiePercentage,
                            player.EquityPercentage
                        )).ToArray(),
                        result.Simulations
                    );

                    return Results.Ok(response);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            });
        }
    }
}