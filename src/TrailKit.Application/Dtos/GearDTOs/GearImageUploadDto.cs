// Author: Alison
// Purpose: The DTO for uploading gear images.

namespace TrailKit.Application.Dtos.GearDTOs;

public record GearImageUploadDto(
    Stream Content,
    string Extension
    );