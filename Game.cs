using GAMMidterm.Utility;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace GAMMidterm
{
    internal class Game : GameWindow
    {
        private Vector3 lightPos, lightColor, objectColor;
        private bool isFlashlightOn = true;
        private bool eKeyPressed = false;

        // Collision boundaries for each section of the hallway
        private readonly (float minX, float maxX, float minZ, float maxZ)[] hallwaySections = new[]
        {
            // Original 6 sections
            (-0.85f, 0.85f, 3.15f, 5.85f),      // Section 1
            (-6.85f, -1.15f, 3.15f, 4.35f),     // Section 2
            (-6.85f, -5.15f, 0.15f, 2.85f),     // Section 3
            (-4.85f, 0.85f, 0.15f, 1.35f),      // Section 4
            (-0.85f, 0.85f, -2.85f, -0.15f),    // Section 5
            (-6.85f, -1.15f, -2.85f, -1.65f),   // Section 6

            // New "Seam" boxes to bridge the gaps
            (-1.15f, -0.85f, 3.15f, 4.35f),     // Seam 1-2
            (-6.85f, -5.15f, 2.85f, 3.15f),     // Seam 2-3
            (-5.15f, -4.85f, 0.15f, 1.35f),     // Seam 3-4
            (-0.85f, 0.85f, -0.15f, 0.15f),     // Seam 4-5
            (-1.15f, -0.85f, -2.85f, -1.65f)    // Seam 5-6
        };

        // Replace the _vertices array in Game.cs with this:
        private readonly float[] _vertices =
        {
            // Floor-1 (0-3)
            -1.0f, 0.0f,  6.0f,  0.0f, 1.0f, 0.0f,  0.0f, 0.0f,
             1.0f, 0.0f,  6.0f,  0.0f, 1.0f, 0.0f,  1.0f, 0.0f,
             1.0f, 0.0f,  3.0f,  0.0f, 1.0f, 0.0f,  1.0f, 2.0f,
            -1.0f, 0.0f,  3.0f,  0.0f, 1.0f, 0.0f,  0.0f, 2.0f,
    
            // Left wall (4-7)
            -1.0f, 0.0f,  6.0f,  1.0f, 0.0f, 0.0f,  0.0f, 0.0f,
            -1.0f, 0.0f,  4.5f,  1.0f, 0.0f, 0.0f,  1.0f, 0.0f,
            -1.0f, 1.0f,  4.5f,  1.0f, 0.0f, 0.0f,  1.0f, 1.0f,
            -1.0f, 1.0f,  6.0f,  1.0f, 0.0f, 0.0f,  0.0f, 1.0f,
    
            // Right wall (8-11)
             1.0f, 0.0f,  6.0f, -1.0f, 0.0f, 0.0f,  0.0f, 0.0f,
             1.0f, 1.0f,  6.0f, -1.0f, 0.0f, 0.0f,  0.0f, 1.0f,
             1.0f, 1.0f,  3.0f, -1.0f, 0.0f, 0.0f,  2.0f, 1.0f,
             1.0f, 0.0f,  3.0f, -1.0f, 0.0f, 0.0f,  2.0f, 0.0f,
    
            // Back wall (12-15)
            -1.0f, 0.0f,  6.0f,  0.0f, 0.0f, -1.0f,  0.0f, 0.0f,
            -1.0f, 1.0f,  6.0f,  0.0f, 0.0f, -1.0f,  0.0f, 1.0f,
             1.0f, 1.0f,  6.0f,  0.0f, 0.0f, -1.0f,  1.0f, 1.0f,
             1.0f, 0.0f,  6.0f,  0.0f, 0.0f, -1.0f,  1.0f, 0.0f,

            // Front wall (16-19)
             1.0f, 0.0f,  3.0f,  0.0f, 0.0f,  1.0f,  0.0f, 0.0f,
             1.0f, 1.0f,  3.0f,  0.0f, 0.0f,  1.0f,  0.0f, 1.0f,
            -5.0f, 1.0f,  3.0f,  0.0f, 0.0f,  1.0f,  3.0f, 1.0f,
            -5.0f, 0.0f,  3.0f,  0.0f, 0.0f,  1.0f,  3.0f, 0.0f,

            // Offset wall (20-23)
            -7.0f, 0.0f,  4.5f,  0.0f, 0.0f, -1.0f,  0.0f, 0.0f,
            -7.0f, 1.0f,  4.5f,  0.0f, 0.0f, -1.0f,  0.0f, 1.0f,
            -1.0f, 1.0f,  4.5f,  0.0f, 0.0f, -1.0f,  3.0f, 1.0f,
            -1.0f, 0.0f,  4.5f,  0.0f, 0.0f, -1.0f,  3.0f, 0.0f,

            // Floor-2 (24-27)
            -7.0f, 0.0f,  4.5f,  0.0f, 1.0f, 0.0f,  0.0f, 0.0f,
            -1.0f, 0.0f,  4.5f,  0.0f, 1.0f, 0.0f,  3.0f, 0.0f,
            -1.0f, 0.0f,  3.0f,  0.0f, 1.0f, 0.0f,  3.0f, 1.0f,
            -7.0f, 0.0f,  3.0f,  0.0f, 1.0f, 0.0f,  0.0f, 1.0f,

            // Left wall-2 (28-31)
            -7.0f, 0.0f,  4.5f,  1.0f, 0.0f, 0.0f,  0.0f, 0.0f,
            -7.0f, 0.0f,  0.0f,  1.0f, 0.0f, 0.0f,  3.0f, 0.0f,
            -7.0f, 1.0f,  0.0f,  1.0f, 0.0f, 0.0f,  3.0f, 1.0f,
            -7.0f, 1.0f,  4.5f,  1.0f, 0.0f, 0.0f,  0.0f, 1.0f,

            // Right wall-2 (32-35)
            -5.0f, 0.0f,  3.0f, -1.0f, 0.0f, 0.0f,  0.0f, 0.0f,
            -5.0f, 1.0f,  3.0f, -1.0f, 0.0f, 0.0f,  0.0f, 1.0f,
            -5.0f, 1.0f,  1.5f, -1.0f, 0.0f, 0.0f,  1.0f, 1.0f,
            -5.0f, 0.0f,  1.5f, -1.0f, 0.0f, 0.0f,  1.0f, 0.0f,

            // Floor-3 (36-39)
            -7.0f, 0.0f,  0.0f,  0.0f, 1.0f, 0.0f,  0.0f, 0.0f,
            -5.0f, 0.0f,  0.0f,  0.0f, 1.0f, 0.0f,  1.0f, 0.0f,
            -5.0f, 0.0f,  3.0f,  0.0f, 1.0f, 0.0f,  1.0f, 2.0f,
            -7.0f, 0.0f,  3.0f,  0.0f, 1.0f, 0.0f,  0.0f, 2.0f,

            // Front wall-2 (40-43)
            -1.0f, 0.0f,  0.0f,  0.0f, 0.0f,  1.0f,  0.0f, 0.0f,
            -1.0f, 1.0f,  0.0f,  0.0f, 0.0f,  1.0f,  0.0f, 1.0f,
            -7.0f, 1.0f,  0.0f,  0.0f, 0.0f,  1.0f,  3.0f, 1.0f,
            -7.0f, 0.0f,  0.0f,  0.0f, 0.0f,  1.0f,  3.0f, 0.0f,

            // Offset wall-2 (44-47)
            -5.0f, 0.0f,  1.5f,  0.0f, 0.0f, -1.0f,  0.0f, 0.0f,
            -5.0f, 1.0f,  1.5f,  0.0f, 0.0f, -1.0f,  0.0f, 1.0f,
             1.0f, 1.0f,  1.5f,  0.0f, 0.0f, -1.0f,  3.0f, 1.0f,
             1.0f, 0.0f,  1.5f,  0.0f, 0.0f, -1.0f,  3.0f, 0.0f,

            // Floor-4 (48-51)
            -5.0f, 0.0f,  0.0f,  0.0f, 1.0f, 0.0f,  0.0f, 0.0f,
             1.0f, 0.0f,  0.0f,  0.0f, 1.0f, 0.0f,  3.0f, 0.0f,
             1.0f, 0.0f,  1.5f,  0.0f, 1.0f, 0.0f,  3.0f, 1.0f,
            -5.0f, 0.0f,  1.5f,  0.0f, 1.0f, 0.0f,  0.0f, 1.0f,

            // Left wall-3 (52-55)
            -1.0f, 0.0f,  0.0f,  1.0f, 0.0f, 0.0f,  0.0f, 0.0f,
            -1.0f, 0.0f, -1.5f,  1.0f, 0.0f, 0.0f,  1.0f, 0.0f,
            -1.0f, 1.0f, -1.5f,  1.0f, 0.0f, 0.0f,  1.0f, 1.0f,
            -1.0f, 1.0f,  0.0f,  1.0f, 0.0f, 0.0f,  0.0f, 1.0f,

            // Right wall-3 (56-59)
             1.0f, 0.0f, -3.0f, -1.0f, 0.0f, 0.0f,  0.0f, 0.0f,
             1.0f, 1.0f, -3.0f, -1.0f, 0.0f, 0.0f,  0.0f, 1.0f,
             1.0f, 1.0f,  1.5f, -1.0f, 0.0f, 0.0f,  3.0f, 1.0f,
             1.0f, 0.0f,  1.5f, -1.0f, 0.0f, 0.0f,  3.0f, 0.0f,

            // Floor-5 (60-63)
            -1.0f, 0.0f,  0.0f,  0.0f, 1.0f, 0.0f,  0.0f, 0.0f,
             1.0f, 0.0f,  0.0f,  0.0f, 1.0f, 0.0f,  1.0f, 0.0f,
             1.0f, 0.0f, -3.0f,  0.0f, 1.0f, 0.0f,  1.0f, 2.0f,
            -1.0f, 0.0f, -3.0f,  0.0f, 1.0f, 0.0f,  0.0f, 2.0f,

            // Front wall-3 (64-67)
             1.0f, 0.0f, -3.0f,  0.0f, 0.0f,  1.0f,  0.0f, 0.0f,
             1.0f, 1.0f, -3.0f,  0.0f, 0.0f,  1.0f,  0.0f, 1.0f,
            -7.0f, 1.0f, -3.0f,  0.0f, 0.0f,  1.0f,  4.0f, 1.0f,
            -7.0f, 0.0f, -3.0f,  0.0f, 0.0f,  1.0f,  4.0f, 0.0f,

            // Offset wall-3 (68-71)
            -7.0f, 0.0f, -1.5f,  0.0f, 0.0f, -1.0f,  0.0f, 0.0f,
            -7.0f, 1.0f, -1.5f,  0.0f, 0.0f, -1.0f,  0.0f, 1.0f,
            -1.0f, 1.0f, -1.5f,  0.0f, 0.0f, -1.0f,  3.0f, 1.0f,
            -1.0f, 0.0f, -1.5f,  0.0f, 0.0f, -1.0f,  3.0f, 0.0f,

            // Floor-6 (72-75)
            -7.0f, 0.0f, -1.5f,  0.0f, 1.0f, 0.0f,  0.0f, 0.0f,
            -1.0f, 0.0f, -1.5f,  0.0f, 1.0f, 0.0f,  3.0f, 0.0f,
            -1.0f, 0.0f, -3.0f,  0.0f, 1.0f, 0.0f,  3.0f, 1.0f,
            -7.0f, 0.0f, -3.0f,  0.0f, 1.0f, 0.0f,  0.0f, 1.0f,

            // Closing Wall (76-79)
            -7.0f, 0.0f, -3.0f,  1.0f, 0.0f, 0.0f,  0.0f, 0.0f,
            -7.0f, 0.0f, -1.5f,  1.0f, 0.0f, 0.0f,  1.0f, 0.0f,
            -7.0f, 1.0f, -1.5f,  1.0f, 0.0f, 0.0f,  1.0f, 1.0f,
            -7.0f, 1.0f, -3.0f,  1.0f, 0.0f, 0.0f,  0.0f, 1.0f,
        };

        // Replace the _indices array in Game.cs with this:
        private readonly uint[] _indices =
        {
            0, 1, 2, 2, 3, 0,       // Floor - 1
            4, 5, 6, 6, 7, 4,       // Left wall
            8, 9, 10, 10, 11, 8,    // Right wall
            12, 13, 14, 14, 15, 12, // Back wall
            16, 17, 18, 18, 19, 16, // Front wall
            20, 21, 22, 22, 23, 20, // Offset wall
            24, 25, 26, 26, 27, 24, // Floor - 2
            28, 29, 30, 30, 31, 28, // Left wall - 2
            32, 33, 34, 34, 35, 32, // Right wall - 2
            36, 37, 38, 38, 39, 36, // Floor - 3
            40, 41, 42, 42, 43, 40, // Front wall - 2
            44, 45, 46, 46, 47, 44, // Offset wall - 2
            48, 49, 50, 50, 51, 48, // Floor - 4
            52, 53, 54, 54, 55, 52, // Left wall - 3
            56, 57, 58, 58, 59, 56, // Right wall - 3
            60, 61, 62, 62, 63, 60, // Floor - 5
            64, 65, 66, 66, 67, 64, // Front wall - 3
            68, 69, 70, 70, 71, 68, // Offset wall - 3
            72, 73, 74, 74, 75, 72, // Floor - 6
            76, 77, 78, 78, 79, 76  // Closing wall
        };

        private int _elementBufferObject;

        private int _vertexBufferObject;

        private int _vertexArrayObject;

        private Shader _shader;

        private Camera _camera;

        private Texture _texture;

        private bool _firstMove = true;

        private Vector2 _lastPos;

        private double _time;

        public Game(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
            : base(gameWindowSettings, nativeWindowSettings)
        {
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            GL.ClearColor(0.0f, 0.0f, 0.0f, 1.0f);

            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            GL.Disable(EnableCap.CullFace); // Disable face culling to see all faces

            _vertexArrayObject = GL.GenVertexArray();
            GL.BindVertexArray(_vertexArrayObject);

            _vertexBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, _vertices.Length * sizeof(float), _vertices, BufferUsageHint.StaticDraw);

            _elementBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, _elementBufferObject);
            GL.BufferData(BufferTarget.ElementArrayBuffer, _indices.Length * sizeof(uint), _indices, BufferUsageHint.StaticDraw);

            _shader = new Shader("Shaders/vertex.glsl", "Shaders/fragment.glsl");
            _shader.Use();

            var vertexLocation = _shader.GetAttribLocation("aPosition");
            GL.EnableVertexAttribArray(vertexLocation);
            GL.VertexAttribPointer(vertexLocation, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 0);

            var normalLocation = _shader.GetAttribLocation("aNormal");
            GL.EnableVertexAttribArray(normalLocation);
            GL.VertexAttribPointer(normalLocation, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 3 * sizeof(float));

            var texCoordLocation = _shader.GetAttribLocation("aTexCoord");
            GL.EnableVertexAttribArray(texCoordLocation);
            GL.VertexAttribPointer(texCoordLocation, 2, VertexAttribPointerType.Float, false, 8 * sizeof(float), 6 * sizeof(float));

            _texture = Texture.LoadFromFile("Assets/brick-wall.jpg");
            _texture.Use(TextureUnit.Texture0);

            _shader.SetInt("texture0", 0);

            // We initialize the camera so that it is 2 units back from where the rectangle is.
            // We also give it the proper aspect ratio.
            _camera = new Camera(new Vector3(0.0f, 0.5f, 4.5f), Size.X / (float)Size.Y);

            lightColor = new Vector3(1.0f, 1.0f, 1.0f); // White light
            lightPos = _camera.Position; // Light position = Camera position
            objectColor = new Vector3(1.0f, 1.0f, 1.0f); // Blank Color

            // We make the mouse cursor invisible and captured so we can have proper FPS-camera movement.
            CursorState = CursorState.Grabbed;
        }

        private bool IsPositionValid(Vector3 position)
        {
            foreach (var section in hallwaySections)
            {
                if (position.X >= section.minX &&
                    position.X <= section.maxX &&
                    position.Z >= section.minZ &&
                    position.Z <= section.maxZ)
                {
                    return true;
                }
            }
            return false;
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            _time += 4.0 * e.Time;

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            GL.BindVertexArray(_vertexArrayObject);

            _texture.Use(TextureUnit.Texture0);
            _shader.Use();

            var model = Matrix4.Identity;
            _shader.SetMatrix4("model", model);
            _shader.SetMatrix4("view", _camera.GetViewMatrix());
            _shader.SetMatrix4("projection", _camera.GetProjectionMatrix());

            // Flashlight effect - send light position and direction
            if (isFlashlightOn)
            {
                _shader.SetVector3("lightPos", lightPos);
                _shader.SetVector3("lightColor", lightColor);
            }
            else
            {
                // Very dim ambient light when flashlight is off
                _shader.SetVector3("lightPos", lightPos);
                _shader.SetVector3("lightColor", new Vector3(0.0f, 0.0f, 0.0f));
            }

            _shader.SetVector3("objectColor", objectColor);
            _shader.SetVector3("viewPos", _camera.Position);

            GL.DrawElements(PrimitiveType.Triangles, _indices.Length, DrawElementsType.UnsignedInt, 0);

            SwapBuffers();
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);
            if (!IsFocused) // Check to see if the window is focused
            {
                return;
            }

            var input = KeyboardState;

            if (input.IsKeyDown(Keys.Escape))
            {
                Close();
            }

            // Toggle flashlight with E key
            if (input.IsKeyDown(Keys.E))
            {
                if (!eKeyPressed)
                {
                    isFlashlightOn = !isFlashlightOn;
                    eKeyPressed = true;
                }
            }
            else
            {
                eKeyPressed = false;
            }

            const float cameraSpeed = 1.5f;
            const float sensitivity = 0.2f;

            var movementInput = Vector3.Zero;
            if (input.IsKeyDown(Keys.W))
            {
                movementInput += new Vector3(_camera.Front.X, 0, _camera.Front.Z).Normalized();
            }
            if (input.IsKeyDown(Keys.S))
            {
                movementInput -= new Vector3(_camera.Front.X, 0, _camera.Front.Z).Normalized();
            }
            if (input.IsKeyDown(Keys.A))
            {
                movementInput -= new Vector3(_camera.Right.X, 0, _camera.Right.Z).Normalized();
            }
            if (input.IsKeyDown(Keys.D))
            {
                movementInput += new Vector3(_camera.Right.X, 0, _camera.Right.Z).Normalized();
            }

            // Only process movement if there's input
            if (movementInput != Vector3.Zero)
            {
                // Normalize to prevent faster diagonal speed and apply time
                movementInput = movementInput.Normalized() * cameraSpeed * (float)e.Time;

                var newPosition = _camera.Position + movementInput;

                // Create potential new positions for X and Z axes separately
                var newPosX = new Vector3(newPosition.X, 0.5f, _camera.Position.Z);
                var newPosZ = new Vector3(_camera.Position.X, 0.5f, newPosition.Z);

                var currentPos = _camera.Position;

                // Check X-axis movement (Slide along Z axis)
                if (IsPositionValid(newPosX))
                {
                    currentPos.X = newPosX.X;
                }

                // Check Z-axis movement (Slide along X axis)
                if (IsPositionValid(newPosZ))
                {
                    currentPos.Z = newPosZ.Z;
                }

                _camera.Position = currentPos;
            }

            // Get the mouse state
            var mouse = MouseState;

            if (_firstMove) // This bool variable is initially set to true.
            {
                _lastPos = new Vector2(mouse.X, mouse.Y);
                _firstMove = false;
            }
            else
            {
                // Calculate the offset of the mouse position
                var deltaX = mouse.X - _lastPos.X;
                var deltaY = mouse.Y - _lastPos.Y;
                _lastPos = new Vector2(mouse.X, mouse.Y);

                // Apply the camera pitch and yaw (we clamp the pitch in the camera class)
                _camera.Yaw += deltaX * sensitivity;
                _camera.Pitch -= deltaY * sensitivity; // Reversed since y-coordinates range from bottom to top
            }

            lightPos = _camera.Position + _camera.Front * 0.3f; // Update light position to camera position
        }

        // In the mouse wheel function, we manage all the zooming of the camera.
        // This is simply done by changing the FOV of the camera.
        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);

            _camera.Fov -= e.OffsetY;
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);

            GL.Viewport(0, 0, Size.X, Size.Y);
            // We need to update the aspect ratio once the window has been resized.
            _camera.AspectRatio = Size.X / (float)Size.Y;
        }

        protected override void OnUnload()
        {
            // Unbind and delete vbo and ebo
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
            GL.DeleteBuffer(_vertexBufferObject);
            GL.DeleteBuffer(_elementBufferObject);
            // Unbind and delete vao
            GL.BindVertexArray(0);
            GL.DeleteVertexArray(_vertexArrayObject);
            // Delete shader program
            _shader.Unload();
            base.OnUnload();
        }
    }
}
