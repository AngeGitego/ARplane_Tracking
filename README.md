Instructions
In this assignment, you will create a mobile AR experience using Unity and AR Foundation. The objective is to develop a plane-tracking feature that allows users to place and interact with a 3D object on a detected surface. This assignment is designed to help you demonstrate your understanding of AR interactions, touch input, and UI integration in Unity.

Your task is to build an experience that detects either a horizontal or vertical plane, displays a custom plane tracker, spawns a 3D object upon user input, and allows basic manipulation of the object through touch gestures. The experience should be polished, intuitive, and include appropriate UI and visual feedback.

Features to Implement
1. Welcome UI
Add a well designed welcome UI with buttons, pages and other UI elements

Add at least one functional UI element other than a button
2. Custom Plane Tracker
Replace the default Unity plane visualizer with a custom textured mesh.

The plane tracker must visibly display your full name as part of the texture or model.

This tracker should appear only when a plane is detected.

See example of a custom plane detection hereLinks to an external site..
3. Plane Detection
You may choose to detect either a horizontal or vertical plane.

Clearly state your choice in the accompanying documentation.

4. Tap-to-Place Functionality
Allow users to place a 3D object on the detected plane with a single screen tap.

Ensure only one instance of the object can be spawned, subsequent taps should not spawn additional objects.

You can also stop detecting the new planes when an object is already placed on a detected plane.
5. Color Selector UI
Add a UI element (either on the side or bottom of the screen) that allows users to select and apply a color to the spawned object.

The UI should be intuitive and responsive, allowing real-time color changes.

6. Object Manipulation via Touch
Implement touch gestures to allow users to:

Scale the object (e.g., pinch-to-zoom)

Rotate the object (e.g., two-finger twist)

You may use external libraries such as Lean TouchLinks to an external site. or implement your own input system. See an example of object scaling hereLinks to an external site..
