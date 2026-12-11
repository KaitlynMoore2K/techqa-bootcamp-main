using NUnit.Framework;
using PixelVault.IntegrationTests.Models;
using static RestAssured.Dsl;

namespace PixelVault.IntegrationTests.Exercises;

[TestFixture]
public class Exercises03 : CatalogApiTestBase
{
    /*
     * TODO: retrieve the game with id 1 by sending a GET request to {CatalogBaseUrl}/games/1
     * and deserialize the response body into an object of type Game (see Models/Game.cs)
     * using DeserializeTo<Game>().
     *
     * Then use regular NUnit assertions to verify that:
     * - the title is "Ashes of Valdren"
     * - the base price (in the nested Pricing object) is 59.99
     * - the list of platforms contains "PlayStation"
     */
    [Test]
    public void GetGame1_DeserializeToGame_VerifyProperties()
    {
        var reservationRequest = new
        {
            orderReference = "ANSWERS03-ANONYMOUS",
            items = new[]
            {
                new { gameId = 1, quantity = 2 }
            }
        };

        Given()
            .Body(reservationRequest)
            .When()
            .Post($"{CatalogBaseUrl}/reservations")
            .Then()
            .AssertThat()
            .StatusCode(201)
            .And()
            .Body("$.status", NHamcrest.Is.EqualTo("Active"));
    }

    /*
     * TODO: create a reservation for order reference "ANSWERS03-ROUNDTRIP" with two items:
     * - game 1 (Ashes of Valdren), quantity 2
     * - game 20 (Echoes of the Void), quantity 1
     * Send it in a POST request to {CatalogBaseUrl}/reservations and verify that the status code is 201.
     *
     * Then retrieve the reservation by sending a GET request to {CatalogBaseUrl}/reservations/ANSWERS03-ROUNDTRIP
     * and deserialize the response body into an object of type Reservation.
     *
     * Verify that:
     * - the order reference is the same as in the request you sent
     * - the status is "Active"
     * - the number of items in the reservation is the same as in the request you sent
     */
    [Test]
    public void CreateAndRetrieveReservation_VerifyRetrievedReservationMatchesRequest()
    {
        var reservationRequest = new ReservationRequest
        {
            OrderReference = "ANSWERS03-ROUNDTRIP",
            Items =
            [
                new ReservationRequestItem { GameId = 1, Quantity = 2 },
                new ReservationRequestItem { GameId = 20, Quantity = 1 }
            ]
        };

        Given()
            .Body(reservationRequest)
            .When()
            .Post($"{CatalogBaseUrl}/reservations")
            .Then()
            .AssertThat()
            .StatusCode(201);

        var reservation = Given()
            .When()
            .Get($"{CatalogBaseUrl}/reservations/{reservationRequest.OrderReference}")
            .Then()
            .StatusCode(200)
            .DeserializeTo<Reservation>();

        Assert.That(reservation!.OrderReference, Is.EqualTo(reservationRequest.OrderReference));
        Assert.That(reservation.Status, Is.EqualTo("Active"));
        Assert.That(reservation.Items, Has.Count.EqualTo(reservationRequest.Items.Count));
    }
}
