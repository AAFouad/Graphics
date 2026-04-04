using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tao.OpenGl;
using System.Drawing;
using System.Drawing.Imaging;

//include GLM library
using GlmNet;

using System.IO;
using System.Diagnostics;

namespace Graphics
{
    class Renderer
    {
        Shader sh;

        uint veticesBufferID;

        //3D Drawing
        mat4 ModelMatrix;
        mat4 ViewMatrix;
        mat4 ProjectionMatrix;

        int ShaderModelMatrixID;
        int ShaderViewMatrixID;
        int ShaderProjectionMatrixID;

        //Animation/Transformation Variables
        Stopwatch timer;
        float rotationAngle = 0;
        const float rotationSpeed = 0.5f;

        //Public accumulators used in the Form's keyboard events
        public float translationX = 0, translationY = 0, translationZ = 0;

        //The center of the character
        vec3 characterCenter = new vec3(0, 0, 0);

        Texture faceTexture;
        Texture groundTexture;

        public void Initialize()
        {
            string projectPath = Directory.GetParent(Environment.CurrentDirectory).Parent.FullName;
            sh = new Shader(projectPath + "\\Shaders\\SimpleVertexShader.vertexshader", projectPath + "\\Shaders\\SimpleFragmentShader.fragmentshader");

            Gl.glClearColor(0.1f, 0.1f, 0.1f, 1);

            timer = Stopwatch.StartNew();

            faceTexture = new Texture(projectPath + "\\Textures\\face.png", Gl.GL_TEXTURE0);
            groundTexture = new Texture(projectPath + "\\Textures\\ground.png", Gl.GL_TEXTURE0);

            float[] vertices = { 
                // ========================================
                // CUBE 1 : THE HEAD (0 to 23)
                // ========================================

                // Front (The Textuerd Face)
                -0.5f, -0.5f, 0.5f,   0.0f, 0.0f, 0.0f,   0.0f, 1.0f,
                 0.5f, -0.5f, 0.5f,   0.0f, 0.0f, 0.0f,   1.0f, 1.0f,
                 0.5f,  0.5f, 0.5f,   0.0f, 0.0f, 0.0f,   1.0f, 0.0f,
                -0.5f,  0.5f, 0.5f,   0.0f, 0.0f, 0.0f,   0.0f, 0.0f,
                 // Right
                 0.5f, -0.5f,  0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f, -0.5f, -0.5f,  0.6f, 0.6f, 0.2f,   0.0f, 0.0f,
                 0.5f,  0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f,  0.5f,  0.5f,  0.6f, 0.6f, 0.2f,   0.0f, 0.0f,
                 // Back
                 0.5f, -0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                -0.5f, -0.5f, -0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,
                -0.5f,  0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f,  0.5f, -0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,
                 // Left
                -0.5f, -0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                -0.5f, -0.5f,  0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,
                -0.5f,  0.5f,  0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                -0.5f,  0.5f, -0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,
                // Top
                -0.5f,  0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f,  0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f,  0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                -0.5f,  0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                // Bottom
                -0.5f, -0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f, -0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f, -0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                -0.5f, -0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,

                // ========================================
                // CUBE 2: THE BODY & LIMBS (24 to 47)
                // ========================================

                // Front
                -0.5f, -0.5f, 0.5f,   0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f, -0.5f, 0.5f,   0.6f, 0.6f, 0.2f,   0.0f, 0.0f,
                 0.5f,  0.5f, 0.5f,   0.6f, 0.2f, 0.6f,   0.0f, 0.0f,
                -0.5f,  0.5f, 0.5f,   0.6f, 0.6f, 0.2f,   0.0f, 0.0f,
                // Right
                 0.5f, -0.5f,  0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f, -0.5f, -0.5f,  0.6f, 0.6f, 0.2f,   0.0f, 0.0f,
                 0.5f,  0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f,  0.5f,  0.5f,  0.6f, 0.6f, 0.2f,   0.0f, 0.0f,
                 // Back
                 0.5f, -0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                -0.5f, -0.5f, -0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,
                -0.5f,  0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f,  0.5f, -0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,
                 // Left
                -0.5f, -0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                -0.5f, -0.5f,  0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,
                -0.5f,  0.5f,  0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                -0.5f,  0.5f, -0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,
                // Top 
                -0.5f,  0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f,  0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f,  0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                -0.5f,  0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                // Bottom
                -0.5f, -0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f, -0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f, -0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                -0.5f, -0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,

                // ========================================
                // GROUND PLANE (48 to 51)
                // ========================================
               
                -0.5f,  0.0f,  0.5f,   0.0f, 0.0f, 0.0f,    0.0f, 1.0f,
                 0.5f,  0.0f,  0.5f,   0.0f, 0.0f, 0.0f,   3.0f, 1.0f,
                 0.5f,  0.0f, -0.5f,   0.0f, 0.0f, 0.0f,   3.0f,  0.0f,
                -0.5f,  0.0f, -0.5f,   0.0f, 0.0f, 0.0f,    0.0f,  0.0f,

                // ========================================
                // PYRAMID HAT (52 to 63)
                // ========================================
                 0.0f,  0.5f,  0.0f,   0.2f, 0.4f, 0.2f,   0.0f, 0.0f,
                -0.5f, -0.5f,  0.5f,   0.5f, 0.7f, 0.4f,   0.0f, 0.0f,
                 0.5f, -0.5f,  0.5f,   0.5f, 0.7f, 0.4f,    0.0f, 0.0f,
                 0.0f,  0.5f,  0.0f,   0.2f, 0.4f, 0.2f,   0.0f, 0.0f,
                 0.5f, -0.5f,  0.5f,   0.5f, 0.7f, 0.4f,    0.0f, 0.0f,
                 0.5f, -0.5f, -0.5f,   0.5f, 0.7f, 0.4f,   0.0f, 0.0f,
                 0.0f,  0.5f,  0.0f,   0.2f, 0.4f, 0.2f,   0.0f, 0.0f,
                 0.5f, -0.5f, -0.5f,   0.5f, 0.7f, 0.4f,    0.0f, 0.0f,
                -0.5f, -0.5f, -0.5f,   0.5f, 0.7f, 0.4f,    0.0f, 0.0f,
                 0.0f,  0.5f,  0.0f,   0.2f, 0.4f, 0.2f,   0.0f, 0.0f,
                -0.5f, -0.5f, -0.5f,   0.5f, 0.7f, 0.4f,    0.0f, 0.0f,
                -0.5f, -0.5f,  0.5f,   0.5f, 0.7f, 0.4f,    0.0f, 0.0f,

                // ========================================
                // HEXAGON BRIM (64 to 69)
                // ========================================
                -1.0f,  0.0f,  0.0f,     0.4f, 0.5f, 0.8f,   0.0f, 0.0f,
                -0.5f,  0.0f,  0.866f,   0.2f, 0.3f, 0.7f,   0.0f, 0.0f,
                -0.5f,  0.0f, -0.866f,   0.4f, 0.5f, 0.8f,   0.0f, 0.0f,
                 0.5f,  0.0f,  0.866f,   0.2f, 0.3f, 0.7f,   0.0f, 0.0f,
                 0.5f,  0.0f, -0.866f,   0.4f, 0.5f, 0.8f,   0.0f, 0.0f,
                 1.0f,  0.0f,  0.0f,     0.2f, 0.3f, 0.7f,   0.0f, 0.0f,

                // ========================================
                // STARS ( 70 to 75)
                // ========================================
                -10.0f,  12.0f, -15.0f,   1.0f, 1.0f, 1.0f,   0.0f, 0.0f,
                 12.0f,   8.0f, -10.0f,   1.0f, 1.0f, 1.0f,   0.0f, 0.0f,
                  0.0f,  14.0f, -20.0f,   1.0f, 1.0f, 1.0f,   0.0f, 0.0f,
                -12.0f,   5.0f, -12.0f,   1.0f, 1.0f, 1.0f,   0.0f, 0.0f,
                  8.0f,  10.0f, -18.0f,   1.0f, 1.0f, 1.0f,   0.0f, 0.0f,
                 -5.0f,  11.0f, -10.0f,   1.0f, 1.0f, 1.0f,   0.0f, 0.0f,

                // ========================================
                // PENTAGRAM (76 to 81)
                // ========================================
                 0.0f,  1.0f,  0.0f,  1.0f, 1.0f, 0.0f,   0.0f, 0.0f,
                 0.6f, -0.9f, 0.0f,   1.0f, 1.0f, 0.0f,   0.0f, 0.0f,
                -0.9f,  0.3f, 0.0f,   1.0f, 1.0f, 0.0f,   0.0f, 0.0f,
                 0.9f,  0.3f, 0.0f,   1.0f, 1.0f, 0.0f,   0.0f, 0.0f,
                -0.6f, -0.8f, 0.0f,   1.0f, 1.0f, 0.0f,   0.0f, 0.0f,
                 0.0f,  1.0f, 0.0f,   1.0f, 1.0f, 0.0f,   0.0f, 0.0f
            };

            veticesBufferID = GPU.GenerateBuffer(vertices);

            ModelMatrix = new mat4(1);

            ViewMatrix = glm.lookAt(
                        new vec3(0, 15, 25),
                        new vec3(0, 5, 0),
                        new vec3(0, 1, 0)
            );

            ProjectionMatrix = glm.perspective(45.0f, 4.0f / 3.0f, 0.1f, 100.0f);

            sh.UseShader();

            ShaderModelMatrixID = Gl.glGetUniformLocation(sh.ID, "modelMatrix");
            ShaderViewMatrixID = Gl.glGetUniformLocation(sh.ID, "viewMatrix");
            ShaderProjectionMatrixID = Gl.glGetUniformLocation(sh.ID, "projectionMatrix");

            Gl.glUniformMatrix4fv(ShaderModelMatrixID, 1, Gl.GL_FALSE, ModelMatrix.to_array());
            Gl.glUniformMatrix4fv(ShaderViewMatrixID, 1, Gl.GL_FALSE, ViewMatrix.to_array());
            Gl.glUniformMatrix4fv(ShaderProjectionMatrixID, 1, Gl.GL_FALSE, ProjectionMatrix.to_array());
        }

        public void Draw()
        {
            if (sh == null) return;
            sh.UseShader();

            Gl.glEnable(Gl.GL_DEPTH_TEST);
            Gl.glClear(Gl.GL_COLOR_BUFFER_BIT | Gl.GL_DEPTH_BUFFER_BIT);

            Gl.glEnableVertexAttribArray(0);
            Gl.glVertexAttribPointer(0, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 8 * sizeof(float), (IntPtr)0);

            Gl.glEnableVertexAttribArray(1);
            Gl.glVertexAttribPointer(1, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 8 * sizeof(float), (IntPtr)(3 * sizeof(float)));

            Gl.glEnableVertexAttribArray(2);
            Gl.glVertexAttribPointer(2, 2, Gl.GL_FLOAT, Gl.GL_FALSE, 8 * sizeof(float), (IntPtr)(6 * sizeof(float)));

            // 1. The Ground
            DrawShape(new vec3(150, 1, 50), new vec3(0, -8, 0), 48, 4, Gl.GL_QUADS, groundTexture, true);

            // 2. The Stars
            Gl.glPointSize(4.0f);
            DrawShape(new vec3(1, 1, 1), new vec3(0, 0, 0), 70, 6, Gl.GL_POINTS, null, true);

            // 3. The Pentagram
            Gl.glLineWidth(2.0f);
            DrawShape(new vec3(3, 3, 3), new vec3(-15, 15, -15), 76, 6, Gl.GL_LINE_STRIP, null, true);
            Gl.glLineWidth(1.0f);

            // 4. The Animated Character Parts
            DrawShape(new vec3(4, 4, 4), new vec3(0, 6, 0), 0, 24, Gl.GL_QUADS, faceTexture, false);
            DrawShape(new vec3(4, 6, 2), new vec3(0, 1, 0), 24, 24, Gl.GL_QUADS, null, false);
            DrawShape(new vec3(2, 6, 2), new vec3(-3, 1, 0), 24, 24, Gl.GL_QUADS, null, false);
            DrawShape(new vec3(2, 6, 2), new vec3(3, 1, 0), 24, 24, Gl.GL_QUADS, null, false);
            DrawShape(new vec3(2, 6, 2), new vec3(-1, -5, 0), 24, 24, Gl.GL_QUADS, null, false);
            DrawShape(new vec3(2, 6, 2), new vec3(1, -5, 0), 24, 24, Gl.GL_QUADS, null, false);
            // 5. The Animated Brim
            DrawShape(new vec3(4, 1, 4), new vec3(0, 8, 0), 64, 6, Gl.GL_TRIANGLE_STRIP, null, false);
            // 6. The Animated Hat
            DrawShape(new vec3(5, 4, 5), new vec3(0, 10, 0), 52, 12, Gl.GL_TRIANGLES, null, false);

            Gl.glDisableVertexAttribArray(0);
            Gl.glDisableVertexAttribArray(1);
            Gl.glDisableVertexAttribArray(2);
        }

        private void DrawShape(vec3 scaleParams, vec3 translationParams, int startIndex, int count, int primitiveType, Texture tex, bool isStatic)
        {
            List<mat4> partTransforms = new List<mat4>();

            partTransforms.Add(glm.scale(new mat4(1), scaleParams));
            partTransforms.Add(glm.translate(new mat4(1), translationParams));

            if (!isStatic)
            {
                partTransforms.Add(ModelMatrix);
            }

            mat4 finalModel = MathHelper.MultiplyMatrices(partTransforms);
            Gl.glUniformMatrix4fv(ShaderModelMatrixID, 1, Gl.GL_FALSE, finalModel.to_array());

            if (tex != null)
            {
                tex.Bind();
            }
            else
            {
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, 0);
            }

            Gl.glDrawArrays(primitiveType, startIndex, count);
        }

        public void Update()
        {
            if (timer == null) return;
            timer.Stop();
            var deltaTime = timer.ElapsedMilliseconds / 1000.0f;
            rotationAngle += deltaTime * rotationSpeed;

            List<mat4> transformations = new List<mat4>();

            transformations.Add(glm.translate(new mat4(1), -1 * characterCenter));
            transformations.Add(glm.rotate(rotationAngle, new vec3(0, 1, 0)));
            transformations.Add(glm.translate(new mat4(1), characterCenter));

            transformations.Add(glm.translate(new mat4(1), new vec3(translationX, translationY, translationZ)));

            ModelMatrix = MathHelper.MultiplyMatrices(transformations);

            timer.Reset();
            timer.Start();
        }

        public void CleanUp()
        {
            sh.DestroyShader();
            if (faceTexture != null) faceTexture.CleanUp();
            if (groundTexture != null) groundTexture.CleanUp();
        }
    }
}