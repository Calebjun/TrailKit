// Author: Layan
// Purpose: One gear reservation made by a customer, from booking until pickup or cancellation (UC1).

using System.ComponentModel.DataAnnotations;
using TrailKit.Domain.Enums;

namespace TrailKit.Domain.Entities
{
    /// <summary>
    /// Represents a reservation made by a customer for gear rental.
    /// </summary>
    public class Reservation
    {
        /// <summary>The day the customer picks up the gear (date only).</summary>
        private DateTime _pickupDate;

        /// <summary>The day the customer brings the gear back (date only).</summary>
        private DateTime _returnDate;

        /// <summary>The rental price shown to the customer when they reserved.</summary>
        private decimal _rentalPrice;

        /// <summary>The deposit taken at pickup.</summary>
        private decimal _depositAmount;

        /// <summary>Loyalty points used on this reservation (UC7).</summary>
        private int _pointsUsed;

        /// <summary>The discount the points gave, in dollars (UC7).</summary>
        private decimal _discountAmount;

        /// <summary>The primary key of the reservation.</summary>
        [Key]
        public int Id { get; set; }

        /// <summary>The customer who made the reservation.</summary>
        public int CustomerId { get; set; }

        /// <summary>The gear item that is reserved.</summary>
        public int GearId { get; set; }

        /// <summary>
        /// The pickup day. Only the date is kept, the time is removed.
        /// </summary>
        public DateTime PickupDate
        {
            get { return _pickupDate; }
            set { _pickupDate = value.Date; }
        }

        /// <summary>
        /// The return day. Only the date is kept, the time is removed.
        /// </summary>
        public DateTime ReturnDate
        {
            get { return _returnDate; }
            set { _returnDate = value.Date; }
        }

        /// <summary>
        /// The rental price for all the days. It can't be negative.
        /// </summary>
        public decimal RentalPrice
        {
            get { return _rentalPrice; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Rental price cannot be negative.");
                }
                _rentalPrice = value;
            }
        }

        /// <summary>
        /// The deposit for this gear type. It can't be negative.
        /// </summary>
        public decimal DepositAmount
        {
            get { return _depositAmount; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Deposit amount cannot be negative.");
                }
                _depositAmount = value;
            }
        }

        /// <summary>
        /// Loyalty points used on this reservation (UC7). It can't be negative.
        /// </summary>
        public int PointsUsed
        {
            get { return _pointsUsed; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Points used cannot be negative.");
                }
                _pointsUsed = value;
            }
        }

        /// <summary>
        /// The discount the points gave, in dollars (UC7). It can't be negative.
        /// </summary>
        public decimal DiscountAmount
        {
            get { return _discountAmount; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Discount cannot be negative.");
                }
                _discountAmount = value;
            }
        }

        /// <summary>
        /// The current status. It starts as Pending and only changes through Cancel() or MarkFulfilled().
        /// </summary>
        public ReservationStatus Status { get; private set; } = ReservationStatus.Pending;

        /// <summary>When the reservation was made.</summary>
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        /// <summary>
        /// The number of rental days, from pickup to return.
        /// </summary>
        public int Days
        {
            get { return (ReturnDate - PickupDate).Days; }
        }

        /// <summary>
        /// Checks if this reservation takes any of the days from start to end.
        /// Only Pending reservations block dates.
        /// </summary>
        /// <param name="start">The first day to check.</param>
        /// <param name="end">The last day to check.</param>
        /// <returns>True if the dates overlap with this reservation.</returns>
        public bool Overlaps(DateTime start, DateTime end)
        {
            if (Status != ReservationStatus.Pending)
            {
                return false;
            }

            return PickupDate <= end.Date && start.Date <= ReturnDate;
        }

        /// <summary>
        /// Cancels the reservation. Only a Pending reservation can be cancelled.
        /// </summary>
        public void Cancel()
        {
            if (Status != ReservationStatus.Pending)
            {
                throw new InvalidOperationException("Only a Pending reservation can be cancelled.");
            }

            Status = ReservationStatus.Cancelled;
        }

        /// <summary>
        /// Marks the reservation as picked up (used by the Pickup Desk, UC3).
        /// </summary>
        public void MarkFulfilled()
        {
            if (Status != ReservationStatus.Pending)
            {
                throw new InvalidOperationException("Only a Pending reservation can be picked up.");
            }

            Status = ReservationStatus.Fulfilled;
        }
    }
}
