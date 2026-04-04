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
        const float rotationSpeed = 2f;

        //Public accumulators mapped to the Form's keyboard events
        public float translationX = 0, translationY = 0, translationZ = 0;

        //The center of the character
        vec3 characterCenter = new vec3(0, 0, 0);

        Texture faceTexture;

        public void Initialize()
        {
            string projectPath = Directory.GetParent(Environment.CurrentDirectory).Parent.FullName;
            sh = new Shader(projectPath + "\\Shaders\\SimpleVertexShader.vertexshader", projectPath + "\\Shaders\\SimpleFragmentShader.fragmentshader");
            Gl.glClearColor(0.7f, 0.7f, 0.7f, 1);

            timer = Stopwatch.StartNew();

            // Use Gl.GL_TEXTURE0 instead of 1 so the default shader sampler can find it!
            faceTexture = new Texture(projectPath + "\\Textures\\face.png", Gl.GL_TEXTURE0);

            float[] vertices = { 
                // ==========================================
                // CUBE 1: THE HEAD (Vertices 0 to 23)
                // ==========================================
		        // Front Face (Z = 0.5) - ALL BLACK to trigger your Fragment Shader!
                -0.5f, -0.5f, 0.5f,   0.0f, 0.0f, 0.0f,   0.0f, 1.0f,
                 0.5f, -0.5f, 0.5f,   0.0f, 0.0f, 0.0f,   1.0f, 1.0f,
                 0.5f,  0.5f, 0.5f,   0.0f, 0.0f, 0.0f,   1.0f, 0.0f,
                -0.5f,  0.5f, 0.5f,   0.0f, 0.0f, 0.0f,   0.0f, 0.0f,

                // Right Face (X = 0.5) 
                 0.5f, -0.5f,  0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f, -0.5f, -0.5f,  0.6f, 0.6f, 0.2f,   0.0f, 0.0f,
                 0.5f,  0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f,  0.5f,  0.5f,  0.6f, 0.6f, 0.2f,   0.0f, 0.0f,

                // Back Face (Z = -0.5)  
                 0.5f, -0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                -0.5f, -0.5f, -0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,
                -0.5f,  0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f,  0.5f, -0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,

                // Left Face (X = -0.5) 
                -0.5f, -0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                -0.5f, -0.5f,  0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,
                -0.5f,  0.5f,  0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                -0.5f,  0.5f, -0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,

                // Top Face (Y = 0.5) 
                -0.5f,  0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f,  0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f,  0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                -0.5f,  0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,

                // Bottom Face (Y = -0.5)
                -0.5f, -0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f, -0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f, -0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                -0.5f, -0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,

                // ==========================================
                // CUBE 2: THE BODY & LIMBS (Vertices 24 to 47)
                // ==========================================
                // Front Face (Z = 0.5) - NORMAL COLORS so shader skips texture
                -0.5f, -0.5f, 0.5f,   0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f, -0.5f, 0.5f,   0.6f, 0.6f, 0.2f,   0.0f, 0.0f,
                 0.5f,  0.5f, 0.5f,   0.6f, 0.2f, 0.6f,   0.0f, 0.0f,
                -0.5f,  0.5f, 0.5f,   0.6f, 0.6f, 0.2f,   0.0f, 0.0f,

                // Right Face (X = 0.5) 
                 0.5f, -0.5f,  0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f, -0.5f, -0.5f,  0.6f, 0.6f, 0.2f,   0.0f, 0.0f,
                 0.5f,  0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f,  0.5f,  0.5f,  0.6f, 0.6f, 0.2f,   0.0f, 0.0f,

                // Back Face (Z = -0.5) 
                 0.5f, -0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                -0.5f, -0.5f, -0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,
                -0.5f,  0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                 0.5f,  0.5f, -0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,

                // Left Face (X = -0.5) 
                -0.5f, -0.5f, -0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                -0.5f, -0.5f,  0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,
                -0.5f,  0.5f,  0.5f,  0.6f, 0.26f, 0.6f,  0.0f, 0.0f,
                -0.5f,  0.5f, -0.5f,  0.2f, 0.6f, 0.6f,   0.0f, 0.0f,

                // Top Face (Y = 0.5) 
                -0.5f,  0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f,  0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f,  0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                -0.5f,  0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,

                // Bottom Face (Y = -0.5) 
                -0.5f, -0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f, -0.5f, -0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                 0.5f, -0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
                -0.5f, -0.5f,  0.5f,  0.2f, 0.4f, 0.4f,   0.0f, 0.0f,
            };


            veticesBufferID = GPU.GenerateBuffer(vertices);

            // Model Matrix Initialization
            ModelMatrix = new mat4(1);

            // View matrix 
            ViewMatrix = glm.lookAt(
                        new vec3(0, 15, 20),
                        new vec3(0, 6, 0),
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

            //Head 
            DrawBodyPart(new vec3(4, 4, 4), new vec3(0, 6, 0), true);
            //Body 
            DrawBodyPart(new vec3(4, 6, 2), new vec3(0, 1, 0), false);
            //Left Arm 
            DrawBodyPart(new vec3(2, 6, 2), new vec3(-3, 1, 0), false);
            //Right Arm 
            DrawBodyPart(new vec3(2, 6, 2), new vec3(3, 1, 0), false);
            //Left Leg
            DrawBodyPart(new vec3(2, 6, 2), new vec3(-1, -5, 0), false);
            //Right Leg
            DrawBodyPart(new vec3(2, 6, 2), new vec3(1, -5, 0), false);

            Gl.glDisableVertexAttribArray(0);
            Gl.glDisableVertexAttribArray(1);
            Gl.glDisableVertexAttribArray(2);
        }

        private void DrawBodyPart(vec3 scaleParams, vec3 translationParams, bool isFace = false)
        {
            List<mat4> partTransforms = new List<mat4>();

            partTransforms.Add(glm.scale(new mat4(1), scaleParams));
            partTransforms.Add(glm.translate(new mat4(1), translationParams));
            partTransforms.Add(ModelMatrix);

            mat4 finalModel = MathHelper.MultiplyMatrices(partTransforms);

            Gl.glUniformMatrix4fv(ShaderModelMatrixID, 1, Gl.GL_FALSE, finalModel.to_array());

            if (isFace)
            {
                // Draw CUBE 1 (Starts at index 0). The face is completely black, triggering your texture!
                faceTexture.Bind();
                Gl.glDrawArrays(Gl.GL_QUADS, 0, 24);
            }
            else
            {
                // Draw CUBE 2 (Starts at index 24). The face is colored, so your shader ignores the texture.
                Gl.glBindTexture(Gl.GL_TEXTURE_2D, 0);
                Gl.glDrawArrays(Gl.GL_QUADS, 24, 24);
            }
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

            //The translations are set by the Form events
            transformations.Add(glm.translate(new mat4(1), new vec3(translationX, translationY, translationZ)));

            ModelMatrix = MathHelper.MultiplyMatrices(transformations);

            timer.Reset();
            timer.Start();
        }

        public void CleanUp()
        {
            sh.DestroyShader();
            if (faceTexture != null) faceTexture.CleanUp();
        }
    }
}