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
        private DateTime _pickupDate;
        private DateTime _returnDate;
        private decimal _rentalPrice;
        private decimal _depositAmount;

        [Key]
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public int GearId { get; set; }

        public DateTime PickupDate
        {
            get { return _pickupDate; }
            set { _pickupDate = value.Date; }
        }

        public DateTime ReturnDate
        {
            get { return _returnDate; }
            set { _returnDate = value.Date; }
        }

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

        public ReservationStatus Status { get; private set; } = ReservationStatus.Pending;

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public int Days
        {
            get { return (ReturnDate - PickupDate).Days; }
        }

        public bool Overlaps(DateTime start, DateTime end)
        {
            if (Status != ReservationStatus.Pending)
            {
                return false;
            }

            return PickupDate <= end.Date && start.Date <= ReturnDate;
        }

        public void Cancel()
        {
            if (Status != ReservationStatus.Pending)
            {
                throw new InvalidOperationException("Only a Pending reservation can be cancelled.");
            }

            Status = ReservationStatus.Cancelled;
        }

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
