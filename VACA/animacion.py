from ursina import *
import librosa
import numpy as np
import os
import pygame

AUDIO_FILE = "vaca_lola_cover.mp3"
MODELO_3D = "modelo_vaca.glb"

if not os.path.exists(AUDIO_FILE):
    print(f"\n[ERROR] No se encuentra el archivo: '{AUDIO_FILE}'")
    sys.exit()

app = Ursina()

window.title = "La Vaca Lola - Entorno 3D (Prado Realista y Coreografía)"
window.borderless = False

cielo = Sky(texture='sky_default')
scene.fog_density = 0.015
scene.fog_color = color.color(210, 0.2, 0.9)

sol = DirectionalLight(y=10, x=5, z=-5, shadows=True)
sol.look_at(Vec3(0, 0, 0))
luz_ambiental = AmbientLight(color=color.rgba(150, 150, 150, 0.4))

suelo = Entity(
    model='plane',
    texture='grass',
    texture_scale=(50, 50),
    scale=(200, 1, 200),
    color=color.hex('#88FF88')
)

vaca = Entity(
    model=MODELO_3D, 
    texture='white_cube', 
    scale=2, 
    y=0, 
    rotation_y=180
)
vaca.start_scale = vaca.scale

camara_libre = EditorCamera()

print("Analizando picos de ritmo del MP3...")
try:
    y, sr = librosa.load(AUDIO_FILE)
    tempo, beat_frames = librosa.beat.beat_track(y=y, sr=sr)
    beat_times = librosa.frames_to_time(beat_frames, sr=sr)
except Exception as e:
    beat_times = np.arange(0, 600, 60 / 120)

pygame.mixer.init()
pygame.mixer.music.load(AUDIO_FILE)
pygame.mixer.music.play()

beat_index = 0

def update():
    global beat_index
    
    tiempo_actual = pygame.mixer.music.get_pos() / 1000.0
    
    if beat_index < len(beat_times):
        if tiempo_actual >= beat_times[beat_index]:
            
            paso = beat_index % 4 
            
            vaca.animate_y(0.8, duration=0.1, curve=curve.out_sine)
            invoke(lambda: vaca.animate_y(0, duration=0.15, curve=curve.in_bounce), delay=0.1)

            
            if paso == 0:
                vaca.animate_x(2, duration=0.2, curve=curve.in_out_quad)
                vaca.animate_rotation_z(15, duration=0.1, curve=curve.out_expo)
                invoke(lambda: vaca.animate_rotation_z(0, duration=0.1), delay=0.1)
                
            elif paso == 1:
                vaca.animate_x(-2, duration=0.2, curve=curve.in_out_quad)
                vaca.animate_rotation_z(-15, duration=0.1, curve=curve.out_expo)
                invoke(lambda: vaca.animate_rotation_z(0, duration=0.1), delay=0.1)
                
            elif paso == 2:
                vaca.animate_y(2.5, duration=0.2, curve=curve.out_expo)
                vaca.animate_rotation_y(vaca.rotation_y + 360, duration=0.3, curve=curve.in_out_quad)
                invoke(lambda: vaca.animate_y(0, duration=0.2, curve=curve.out_bounce), delay=0.2)
                
            elif paso == 3:
                vaca.animate_x(0, duration=0.2)
                vaca.animate_scale(vaca.start_scale * Vec3(1.4, 0.5, 1.4), duration=0.1)
                vaca.animate_rotation_x(-30, duration=0.1)
                
                invoke(lambda: vaca.animate_scale(vaca.start_scale, duration=0.2, curve=curve.out_elastic), delay=0.1)
                invoke(lambda: vaca.animate_rotation_x(0, duration=0.15), delay=0.1)

            beat_index += 1

app.run()