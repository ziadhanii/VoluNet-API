using Core.DTOs;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class AttendanceService(VoluNetContext context) : IAttendanceService
{
    public async Task<AttendanceDto> CheckInAsync(string volunteerId, string charityId, string notes = null)
    {
        // Validate volunteer and charity
        var volunteer = await context.Volunteers.FindAsync(volunteerId);
        if (volunteer == null)
            throw new ArgumentException("Volunteer not found");

        var charity = await context.Charities.FindAsync(charityId);
        if (charity == null)
            throw new ArgumentException("Charity not found");

        // Check if volunteer is already checked in
        var currentAttendance = await GetCurrentAttendanceAsync(volunteerId, charityId);
        if (currentAttendance != null)
            throw new InvalidOperationException("Volunteer is already checked in");

        var attendance = new Attendance
        {
            VolunteerId = volunteerId,
            CharityId = charityId,
            CheckInTime = DateTime.UtcNow,
            Notes = notes
        };

        context.Attendances.Add(attendance);
        await context.SaveChangesAsync();

        return await GetAttendanceDtoAsync(attendance);
    }

    public async Task<AttendanceDto> CheckOutAsync(string volunteerId, string charityId, string notes = null)
    {
        var currentAttendance = await context.Attendances
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .FirstOrDefaultAsync(a => 
                a.VolunteerId == volunteerId && 
                a.CharityId == charityId && 
                a.CheckOutTime == null);

        if (currentAttendance == null)
            throw new InvalidOperationException("No active check-in found");

        // Validate check-out time
        if (currentAttendance.CheckInTime > DateTime.UtcNow)
            throw new InvalidOperationException("Check-in time cannot be in the future");

        currentAttendance.CheckOutTime = DateTime.UtcNow;
        currentAttendance.Notes = notes;
        await context.SaveChangesAsync();

        return await GetAttendanceDtoAsync(currentAttendance);
    }

    public async Task<(IEnumerable<AttendanceDto> Attendances, int TotalCount)> GetVolunteerAttendanceAsync(
        string volunteerId, 
        DateTime? startDate = null, 
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10)
    {
        var query = context.Attendances
            .Include(a => a.Charity)
            .Include(a => a.Volunteer)
            .Where(a => a.VolunteerId == volunteerId);

        if (startDate.HasValue)
            query = query.Where(a => a.CheckInTime >= startDate.Value);
        if (endDate.HasValue)
            query = query.Where(a => a.CheckInTime <= endDate.Value);

        var totalCount = await query.CountAsync();

        var attendances = await query
            .OrderByDescending(a => a.CheckInTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (attendances.Select(a => new AttendanceDto
        {
            Id = a.Id,
            CheckInTime = a.CheckInTime,
            CheckOutTime = a.CheckOutTime,
            VolunteerId = a.VolunteerId,
            VolunteerName = a.Volunteer.FullName,
            CharityId = a.CharityId,
            CharityName = a.Charity.FullName,
            Notes = a.Notes,
            Duration = a.CheckOutTime.HasValue ? a.CheckOutTime.Value - a.CheckInTime : null,
            IsActive = a.CheckOutTime == null,
            Status = a.CheckOutTime == null ? "Active" : "Completed"
        }), totalCount);
    }

    public async Task<(IEnumerable<AttendanceDto> Attendances, int TotalCount)> GetCharityAttendanceAsync(
        string charityId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10)
    {
        var query = context.Attendances
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .Where(a => a.CharityId == charityId);

        if (startDate.HasValue)
            query = query.Where(a => a.CheckInTime >= startDate.Value);
        if (endDate.HasValue)
            query = query.Where(a => a.CheckInTime <= endDate.Value);

        var totalCount = await query.CountAsync();

        var attendances = await query
            .OrderByDescending(a => a.CheckInTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (attendances.Select(a => new AttendanceDto
        {
            Id = a.Id,
            CheckInTime = a.CheckInTime,
            CheckOutTime = a.CheckOutTime,
            VolunteerId = a.VolunteerId,
            VolunteerName = a.Volunteer.FullName,
            CharityId = a.CharityId,
            CharityName = a.Charity.FullName,
            Notes = a.Notes,
            Duration = a.CheckOutTime.HasValue ? a.CheckOutTime.Value - a.CheckInTime : null,
            IsActive = a.CheckOutTime == null,
            Status = a.CheckOutTime == null ? "Active" : "Completed"
        }), totalCount);
    }

    public async Task<AttendanceDto?> GetCurrentAttendanceAsync(string volunteerId, string charityId)
    {
        var attendance = await context.Attendances
            .Include(a => a.Volunteer)
            .Include(a => a.Charity)
            .FirstOrDefaultAsync(a => 
                a.VolunteerId == volunteerId && 
                a.CharityId == charityId && 
                a.CheckOutTime == null);

        return attendance != null ? await GetAttendanceDtoAsync(attendance) : null;
    }

    private async Task<AttendanceDto> GetAttendanceDtoAsync(Attendance attendance)
    {
        return new AttendanceDto
        {
            Id = attendance.Id,
            CheckInTime = attendance.CheckInTime,
            CheckOutTime = attendance.CheckOutTime,
            VolunteerId = attendance.VolunteerId,
            VolunteerName = attendance.Volunteer.FullName,
            CharityId = attendance.CharityId,
            CharityName = attendance.Charity.FullName,
            Notes = attendance.Notes,
            Duration = attendance.CheckOutTime.HasValue ? attendance.CheckOutTime.Value - attendance.CheckInTime : null,
            IsActive = attendance.CheckOutTime == null,
            Status = attendance.CheckOutTime == null ? "Active" : "Completed"
        };
    }
}