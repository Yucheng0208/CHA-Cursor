import AppKit
let output = URL(fileURLWithPath: CommandLine.arguments[1])
guard let logo = NSImage(contentsOf: URL(fileURLWithPath: CommandLine.arguments[2])) else { fatalError("Cannot read the logo image") }
try FileManager.default.createDirectory(at: output, withIntermediateDirectories: true)
for base in [16, 32, 128, 256, 512] {
    for scale in [1, 2] {
        let n = base * scale
        let rep = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: n, pixelsHigh: n, bitsPerSample: 8, samplesPerPixel: 4, hasAlpha: true, isPlanar: false, colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)!
        NSGraphicsContext.saveGraphicsState()
        NSGraphicsContext.current = NSGraphicsContext(bitmapImageRep: rep)
        // Cream plate, RGB(252, 248, 237), on Apple's icon grid: the body is 824 of 1024 with a
        // continuous-looking corner, leaving the standard margin for the shadow.
        let side = Double(n) * 824 / 1024, inset = (Double(n) - side) / 2
        NSColor(srgbRed: 252 / 255, green: 248 / 255, blue: 237 / 255, alpha: 1).setFill()
        NSBezierPath(roundedRect: NSRect(x: inset, y: inset, width: side, height: side), xRadius: side * 0.225, yRadius: side * 0.225).fill()
        // The Purin face, centred and kept in proportion.
        let ratio = min(side * 0.78 / logo.size.width, side * 0.78 / logo.size.height)
        let size = NSSize(width: logo.size.width * ratio, height: logo.size.height * ratio)
        NSGraphicsContext.current?.imageInterpolation = .high
        logo.draw(in: NSRect(x: (Double(n) - size.width) / 2, y: (Double(n) - size.height) / 2, width: size.width, height: size.height))
        NSGraphicsContext.restoreGraphicsState()
        let name = "icon_\(base)x\(base)" + (scale == 2 ? "@2x" : "") + ".png"
        try rep.representation(using: .png, properties: [:])!.write(to: output.appendingPathComponent(name))
    }
}
