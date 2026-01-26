// Author: Immanuel Morris
// CSE 5720 – Lab 3
// Date: Fall 2025

import { useState, useEffect } from "react";
import "./App.css";

function App() {

    // HOTEL
    const [hotelName, setHotelName] = useState("");
    const [hotelCity, setHotelCity] = useState("");

    // ROOM
    const [roomHotelNo, setRoomHotelNo] = useState("");
    const [roomNo, setRoomNo] = useState("");
    const [roomType, setRoomType] = useState("");
    const [roomPrice, setRoomPrice] = useState("");

    // GUEST
    const [guestName, setGuestName] = useState("");
    const [guestAddress, setGuestAddress] = useState("");

    // BOOKING
    const [bookingHotelNo, setBookingHotelNo] = useState("");
    const [bookingGuestNo, setBookingGuestNo] = useState("");
    const [bookingRoomNo, setBookingRoomNo] = useState("");
    const [dateFrom, setDateFrom] = useState("");
    const [dateTo, setDateTo] = useState("");

    const [bookings, setBookings] = useState([]);

    const API = "https://localhost:7110/api";

    // LOAD BOOKINGS ON PAGE LOAD
    useEffect(() => {
        fetchBookings();
    }, []);

    // FETCH BOOKINGS (used on load + button)
    const fetchBookings = () => {
        fetch(`${API}/booking`)
            .then(res => res.json())
            .then(data => setBookings(data))
            .catch(err => console.error("Error fetching bookings:", err));
    };

    // ADD HOTEL
    const addHotel = () => {
        fetch(`${API}/hotel`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                hotelNo: 0,
                hotelName: hotelName,
                city: hotelCity
            })
        }).then(() => alert("Hotel Added!"));
    };

    // ADD ROOM
    const addRoom = () => {
        fetch(`${API}/room`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                roomNo: parseInt(roomNo),
                hotelNo: parseInt(roomHotelNo),
                type: roomType,
                price: parseFloat(roomPrice)
            })
        }).then(() => alert("Room Added!"));
    };

    // ADD GUEST
    const addGuest = () => {
        fetch(`${API}/guest`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                guestNo: 0,
                guestName: guestName,
                guestAddress: guestAddress
            })
        }).then(() => alert("Guest Added!"));
    };

    // ADD BOOKING
    const addBooking = () => {
        fetch(`${API}/booking`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                hotelNo: parseInt(bookingHotelNo),
                guestNo: parseInt(bookingGuestNo),
                roomNo: parseInt(bookingRoomNo),
                dateFrom: dateFrom,
                dateTo: dateTo
            })
        }).then(() => {
            alert("Booking Added!");
            fetchBookings(); // refresh list after adding
        });
    };

    return (
        <div className="container">
            <h1>Hotel Management System</h1>

            {/* HOTEL */}
            <div className="card">
                <h2>Add Hotel</h2>
                <input placeholder="Hotel Name" value={hotelName}
                    onChange={e => setHotelName(e.target.value)} />
                <input placeholder="City" value={hotelCity}
                    onChange={e => setHotelCity(e.target.value)} />
                <button onClick={addHotel}>Save Hotel</button>
            </div>

            {/* ROOM */}
            <div className="card">
                <h2>Add Room</h2>
                <input placeholder="Hotel No" value={roomHotelNo}
                    onChange={e => setRoomHotelNo(e.target.value)} />
                <input placeholder="Room No" value={roomNo}
                    onChange={e => setRoomNo(e.target.value)} />
                <input placeholder="Type" value={roomType}
                    onChange={e => setRoomType(e.target.value)} />
                <input placeholder="Price" value={roomPrice}
                    onChange={e => setRoomPrice(e.target.value)} />
                <button onClick={addRoom}>Save Room</button>
            </div>

            {/* GUEST */}
            <div className="card">
                <h2>Add Guest</h2>
                <input placeholder="Guest Name" value={guestName}
                    onChange={e => setGuestName(e.target.value)} />
                <input placeholder="Address" value={guestAddress}
                    onChange={e => setGuestAddress(e.target.value)} />
                <button onClick={addGuest}>Save Guest</button>
            </div>

            {/* BOOKING */}
            <div className="card">
                <h2>Add Booking</h2>
                <input placeholder="Hotel No" value={bookingHotelNo}
                    onChange={e => setBookingHotelNo(e.target.value)} />
                <input placeholder="Guest No" value={bookingGuestNo}
                    onChange={e => setBookingGuestNo(e.target.value)} />
                <input placeholder="Room No" value={bookingRoomNo}
                    onChange={e => setBookingRoomNo(e.target.value)} />
                <input type="date" value={dateFrom}
                    onChange={e => setDateFrom(e.target.value)} />
                <input type="date" value={dateTo}
                    onChange={e => setDateTo(e.target.value)} />
                <button onClick={addBooking}>Save Booking</button>
            </div>

            {/* DISPLAY BOOKINGS */}
            <div className="card">
                <h2>All Bookings</h2>

                {/* Load bookings button */}
                <button
                    onClick={fetchBookings}
                    style={{
                        marginBottom: "15px",
                        background: "#6c63ff",
                        color: "white",
                        padding: "10px 20px",
                        borderRadius: "8px",
                        border: "none",
                        cursor: "pointer",
                        fontSize: "16px"
                    }}
                >
                    Load Bookings
                </button>

                <ul>
                    {bookings.length === 0 ? (
                        <li>No bookings found.</li>
                    ) : (
                        bookings.map((b) => (
                            <li key={`${b.hotelNo}-${b.guestNo}-${b.roomNo}`}>
                                Hotel {b.hotelNo} – Guest {b.guestNo} – Room {b.roomNo}
                                ({new Date(b.dateFrom).toLocaleDateString()} → {new Date(b.dateTo).toLocaleDateString()})
                            </li>
                        ))
                    )}
                </ul>
            </div>
        </div>
    );
}

export default App;
