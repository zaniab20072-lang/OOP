DROP TABLE IF EXISTS EVENT;
DROP TABLE IF EXISTS ARTIST;
DROP TABLE IF EXISTS CUSTOMER;
DROP TABLE IF EXISTS FEEDBACK;

CREATE TABLE EVENT (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EventID VARCHAR(50) NOT NULL,
    EventName VARCHAR(250) NOT NULL,
    EventDate VARCHAR(50) NOT NULL,
    TotalSeats INT NOT NULL,
    TicketPrice REAL NOT NULL,
    RemainingSeats INT NOT NULL,
    FreeThings VARCHAR(250) NOT NULL
);

CREATE TABLE ARTIST (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ArtistID VARCHAR(50) NOT NULL,
    ArtistName VARCHAR(250) NOT NULL,
    ArtistEvent VARCHAR(250) NOT NULL,
    Payment REAL NOT NULL,
    Description VARCHAR(250) NOT NULL
);

CREATE TABLE CUSTOMER (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName VARCHAR(250) NOT NULL,
    BookingEvent VARCHAR(250) NOT NULL,
    BookingSeats INT NOT NULL,
    TotalBill REAL NOT NULL
);

CREATE TABLE FEEDBACK (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FeedbackText VARCHAR(500) NOT NULL
);




INSERT INTO EVENT (EventID, EventName, EventDate, TotalSeats, TicketPrice, RemainingSeats, FreeThings) VALUES
('EA103', 'Comedy Show', '13-Nov-2026', 150, 1500, 80, 'Free Snacks + Soft Drink + Photo Booth'),
('B104', 'Food Festival', '14-Nov-2026', 300, 2000, 225, 'Free Tasting Coupon + Water Bottle + Gift Card'),
('SD105', 'Art Exhibition', '15-Nov-2026', 60, 35000, 35, 'Art Brochure + Free Coffee + Souvenir'),
('ZC203', 'Fashion Show', '20-Nov-2026', 75, 3000, 15, 'Welcome Drink + Free Makeup Sample + Parking'),
('BN190', 'Movie Premiere', '22-Nov-2026', 30, 8000, 17, 'Popcorn + Soft Drink + Poster'),
('GV556', 'Cultural Night', '23-Nov-2026', 67, 2500, 56, 'Dinner + Tea + Reserved Seating'),
('EH108', 'Business Party', '29-Nov-2026', 50, 4000, 25, 'Conference + Lunch + Free WiFi'),
('D901', 'My Picture', '15-Nov-2026', 34, 1500, 12, 'Welcome Drinks + Pictures + Parking'),
('H304', 'Movie Night', '30-Nov-2026', 45, 6000, 23, 'Dinner + welcome Drinks + Reserved seats'),
('J101', 'Music Concert', '11-Nov-2026', 200, 5000, 138, 'Free Parking + Welcome Drink + VIP Badge');

INSERT INTO ARTIST (ArtistID, ArtistName, ArtistEvent, Payment, Description) VALUES
('E101', 'Hamza Rehan', 'Music Concert', 80000, 'Sufi and pop singer'),
('A102', 'Zara Mirza', 'Comedy Show', 30000, 'Stand-up comedian'),
('E103', 'Chef Imran', 'Food Festival', 60000, 'Celebrity chef'),
('A104', 'Mehwish Anwar', 'Art Exhibition', 40000, 'Contemporary painter'),
('E105', 'Sana Tariq', 'Fashion Show', 70000, 'Fashion designer and stylist'),
('A108', 'Ustad Rashid', 'Cultural Night', 55000, 'Classical music performer'),
('A109', 'Dr. Ayesha', 'Business Party', 100000, 'Keynote speaker');

INSERT INTO CUSTOMER (CustomerName, BookingEvent, BookingSeats, TotalBill) VALUES
('Zainab Adnan', 'Music Concert', 10, 15000),
('Adnan Younas', 'Comedy Show', 20, 30000),
('Zainab Adnan', 'Business Party', 2, 8000),
('Momina Adnan', 'Fashion Show', 4, 12000),
('Hamza Adnan', 'Food Festival', 10, 20000),
('Unknown Person', 'Business Party', 3, 12000);

INSERT INTO FEEDBACK (FeedbackText) VALUES
('I Am Satisfied With This Software.'),
('Very Excellent Expereince'),
('Very Good and Amazing I am impressed with the Color Format'),
('Appriciable Project !');



SELECT * FROM EVENT;
SELECT * FROM ARTIST;
SELECT * FROM CUSTOMER;
SELECT * FROM FEEDBACK;