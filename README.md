# Winterflood
Booking App Web API

# Testing the API with Swagger

This project uses [Swagger](https://swagger.io/) for interactive API documentation and testing.

## How to Test the API

1. **Run the API Project**

   Open a terminal in the `api/` directory and run:

   ```sh
   dotnet run
   ```

2. **Open Swagger UI**

   Visit [http://localhost:5154/swagger](http://localhost:5154/swagger) in your browser.

3. **Test Booking API Methods**

   - **Create a Booking:**  
     Use the `POST /api/bookings` endpoint. Fill in the booking details and click "Execute" to create a new booking.

   - **Get All Bookings:**  
     Use the `GET /api/bookings` endpoint to retrieve a list of all bookings.

   - **Get Booking by ID:**  
     Use the `GET /api/bookings/{id}` endpoint. Enter a booking ID to fetch details for a specific booking.

   - **Update a Booking:**  
     Use the `PUT /api/bookings/{id}` endpoint. Provide the booking ID and updated details, then execute the request.

   - **Delete a Booking:**  
     Use the `DELETE /api/bookings/{id}` endpoint. Enter the booking ID to remove a booking.

4. **View Request and Response**

   Swagger UI will show the request payload, response status, and returned data for each method.

## Notes

- Ensure the API is running before accessing Swagger UI.
- Use valid data formats as shown in the Swagger documentation for each endpoint.