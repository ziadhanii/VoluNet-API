namespace Core.Errors;

public static class ImageErrors
{
    public static readonly Error Missing = new("Image.Missing",
        "No image was supplied.", 400);
    public static readonly Error UnsupportedType = new("Image.UnsupportedType",
        "Only .jpg, .jpeg and .png images are accepted.", 400);
    public static readonly Error TooLarge = new("Image.TooLarge",
        "The image is larger than 1 MB.", 400);
    public static readonly Error SaveFailed = new("Image.SaveFailed",
        "We couldn't store the image. Please try again.", 500);
}
