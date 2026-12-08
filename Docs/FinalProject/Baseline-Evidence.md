# Final Project: building comparison evidence

## Baseline: original buildings, after traffic adjustment

Source: user-supplied Unity Profiler screenshot; connected player “Nattapon - Sandwich Game”. Selected frame 834 / 2278. This is one frame, not an average or median of the capture.

- Batches: 4,269
- SetPass Calls: approximately 2.2k (rounded UI)
- Draw Calls: approximately 4.3k (rounded UI)
- Triangles: approximately 715.6k
- Vertices: approximately 1.2M (graph approximately 1.23M)
- Shadow Casters: 1,962
- Used Textures: 71 / 19.4 MB
- Render Textures: 72 / 0.52 GB (Unity-reported render texture size; not total process memory)
- Dynamic batching: Batched Draw Calls 10; Batches 10
- Static batching: Batched Draw Calls 0; Batches 0
- Instancing: Batched Draw Calls 11; Batches 8

Evidence image: Evidence/Baseline-Rendering-frame834.png

User reports traffic settings were adjusted and a new Build was made after recommendation MaxCars 4 and SpawnInterval 5/5. Actual saved settings/build identity still require confirmation before final presentation.

Earlier separate CPU capture: frame 17513 / 19392, CPU 7.10 ms, PlayerLoop 7.08 ms, WaitForLastPresent approximately 4.41 ms. Do not present those CPU values as belonging to frame 834.

Pending: CPU Timeline for frame 834, GPU timing if available, saved profiler capture, measured capture statistics and controlled building comparison. Rendering counts include the entire frame and multiple passes; they do not isolate building costs. No building bottleneck has been established yet. Render Scale 2 was retained during compatibility repair; resolution and active quality must be documented for both Before and After.

## CPU Timeline for the same baseline frame 834 / 2278

Source: user screenshot Evidence/Baseline-CPU-frame834.png, connected player Nattapon - Sandwich Game.
- CPU frame: 5.98 ms
- Main Thread PlayerLoop: 5.96 ms
- GfxDeviceD3D12.WaitForLastPresent: 2.39 ms (nested DXGI.WaitOnSwapChain also 2.39 ms; do not add them)
- Inl_UniversalRenderTotal: approximately 1.52 ms (main thread marker)
- Selected-frame Render Thread RenderLoop block: approximately 1.51 ms (not an independently measured GPU time or sum of all render-thread work)
- GPU: unavailable (-- ms)

These are single-frame samples, not capture averages. Present waiting does not by itself establish GPU saturation or a building bottleneck. CPU screenshot and Rendering screenshot share frame 834 and can be presented together. Save this profiler capture before another recording so analysis can use multiple frames and spikes.

## Frame Timing: separate baseline frame 4116 / 5207

Evidence: Evidence/Baseline-FrameTiming-frame4116.png. Module displayed is Frame Timing, not GPU Usage.
- GPU Frame Time: 3.74 ms
- CPU Total Frame Time: 7.05 ms
- Rendering graph labels, rounded: Batches about 5.01k; SetPass Calls about 2.75k; Triangles about 809.85k; Vertices about 1.36M.

Do not combine these figures with frame 834 as if simultaneous. CPU Total Frame Time can include waits; CPU > GPU alone does not establish CPU workload saturation. Both shown timing values are below the proposed 16.67 ms target in this one frame; not proof of sustained 60 FPS or absence of spikes. No per-pass GPU breakdown is shown. Next: save this capture separately and inspect CPU Timeline for frame 4116 to distinguish work from waiting. User confirmed earlier baseline capture saved; saved capture visible in screenshot.

## CPU Usage Timeline: selected frame 4116 / 5207

Evidence: Evidence/Baseline-CPU-frame4116.png.
- CPU Usage frame header: 7.82 ms
- Main Thread PlayerLoop: 7.79 ms
- GfxDeviceD3D12.WaitForLastPresent: 2.76 ms; nested DXGI.WaitOnSwapChain also 2.76 ms, not additive.
- Main Thread Inl_UniversalRenderTotal: 2.07 ms (nested marker).
- Render Thread selected RenderLoop block: 1.88 ms; nested ExecuteRenderGraph: 1.71 ms. These are marker durations, not total GPU frame time.

Earlier Frame Timing module for selected index 4116 showed CPU Total Frame Time 7.05 ms and GPU Frame Time 3.74 ms. Keep module-specific labels and original screenshots; do not overwrite one CPU value with the other, assume identical measurement definitions, or derive active CPU cost by subtracting waits across modules. Both screenshots display selected index 4116 / 5207, but capture identity has not been independently inspected. These samples do not establish a building bottleneck. Next save this capture separately with Frame Timing data before isolating building draw costs.

## Frame Debugger: event 1985, sidewalk outline

Evidence: Evidence/Baseline-FrameDebugger-event1985.png, connected player Nattapon - Sandwich Game.
- Mesh: Sidewalk_10_ToonOutline (sidewalk, not a building)
- Shader: SandwichGame/Simple Toon URP
- LightMode: SRPDEFAULTUNLIT
- Pass: Outline (1)
- Batch cause: SRP: Node is not compatible with SRP Batcher
- Selected event: Draw Calls 1; Vertices 24; Indices 36
- Render target: 3840 x 2160
- Event tree shows Draw Main Light Shadowmap 1745 and DrawOpaqueObjects 1788; these are event counts for the entire pass, not building-only draw counts or timings.

This demonstrates an outline draw and SRP Batcher incompatibility for the selected sidewalk event only. Do not extrapolate the cause to every event in RenderLoop.Draw (1558) or to all buildings. Next sample a later event directly by event number to locate a building without iterating every draw.

## Original building structure: Building_B1

Evidence: Evidence/Baseline-BuildingB1-Materials.png (user Inspector screenshot).
- Mesh Filter: Building_B1_ToonOutline.
- Mesh Renderer: 11 material slots (Element 0 through 10); Cast Shadows On.
- Repeated displayed material names: Element 0/5/8; Element 1/7 (Windows no light); Element 9/10. Seven distinct displayed names across 11 slots, subject to confirming actual asset references.
- Mesh Collider enabled in previous Inspector screenshot; original collider mesh Building_B1. Presence alone does not establish a physics cost bottleneck.
- Multiple material slots are a candidate source of submesh submissions across shader passes, not proof of 11 total draw calls, nor proof that material count alone limits performance. Replacing repeated material references without merging submeshes does not automatically reduce draw submissions. Building shader/pass still needs direct confirmation; sidewalk shader evidence must not be attributed automatically to buildings.

Next user step: select the Element 0 material asset and inspect its Shader before comparing with the friend's building. No material edits yet.

## Confirmed building material Shader

Evidence: Evidence/Baseline-BuildingB1-MaterialShader.png.
Selected material: A3_c4d3a0c81c5ffb34889379e1a1cf85bb, inspected from Building_B1 Element 0 (also shown by name in slots 5/8).
- Shader: SandwichGame/Simple Toon URP
- Outline Width (pixels): 2
- Ambient: 0.6
- Segmented: enabled; Steps 3; Smoothness 0.1
- Texture: None in selected material; this does not imply other building materials have no textures.

This directly confirms the selected building material uses the custom toon shader and has outline settings. It does not yet prove which building passes were executed in the captured frame or how much building work costs. Candidate comparison: original multi-material building versus friend's replacement building under identical scene, shader strategy, camera, traffic and rendering settings. If replacement also changes materials/shader, report it as a combined geometry/material change, not geometry-only optimization. No replacement imported or applied in this step.

## Friend assets imported (no scene replacement)

Imported into Assets/Art/FriendBuildings: FBX, Texture, Materials, Prefabs.
Unity inspection: A 296 vertices / 148 triangles; B 87 vertices / 44 triangles; C 44 vertices / 22 triangles. Each imported model has one submesh and one material slot; each texture is 512x512. See FriendBuildings-Import.txt for dimensions. These are per-asset topology counts, not measured frame draw-call savings or FPS gains.
Materials cloned from original inspected building material, using SandwichGame/Simple Toon URP, original outline settings and white tint with the corresponding friend atlas. A visually inspected in Prefab Mode: upright tower with blue facade, textured windows and light roof. Original scene buildings were not replaced. Need fit replacement dimensions and check B/C visuals in context before capturing After. No geometry-only improvement claim: replacement changes material layout and textures as well.

## Replacement implementation (not performance validation)

See BuildingReplacement.txt. Loaded scene saved with backup Designs/Backups/BuildingReplacement/20261207-134213/SampleScene.unity. Original groups Building_C1_prefab, Building_B1_prefab and Building_K_prefab disabled, retaining original objects for rollback. Four old core building renderers replaced with four new prefabs (C, A, A, B). Old total core material slots 50 (14+11+11+14), new total 4, not a measured draw-call reduction. B1 pair originally overlapped; new pair separated within combined footprint by 1m. Geometry, material layout, textures and that pair's placement all changed; disclose these in Before/After interpretation.

Dimensions fitted to original world-space bounds and base height using nonuniform scale. Camera, traffic and graphics settings were not intentionally changed. Camera component checked unchanged against backup. Editor camera preview Evidence/Replacement-EditorCamera.png checked visually: replacement background buildings visible behind existing street/shop foreground. This is an EDITOR composition preview, not a gameplay or performance capture (characters are in editor poses, UI may be absent). User should build into a separate After folder and capture gameplay/performance under same conditions before claiming improvements.

## After: user gameplay and CPU screenshots

User states replacement scene was built. Gameplay screenshot Evidence/AfterBuildings-Gameplay-Day1-1m27.png: Day 1, time 1:27, Sales 0/200, three lives, Development Build watermark. New facade textures visible behind street; composition changes include different building shapes/colors and removal/occlusion of previously visible shop/fire-station facades. Visual quality trade-off must be shown honestly. Characters/order bubbles differ from the earlier baseline gameplay screenshot, so these are comparable viewpoints/time labels, not identical runtime workloads. Build path/settings have not been independently verified for this capture.

CPU evidence: Evidence/AfterBuildings-CPU-frame6163.png, frame 6163 / 6530, connected Nattapon - Sandwich Game.
- CPU Usage header: 6.23 ms
- Main Thread PlayerLoop: 6.20 ms
- GfxDeviceD3D12.WaitForLastPresent: 2.03 ms; nested DXGI.WaitOnSwapChain approximately 2.02 ms (not additive)
- Main Thread Inl_UniversalRenderTotal: 2.09 ms
- Render Thread selected RenderLoop block: 1.73 ms; nested ExecuteRenderGraph: 1.45 ms
- GPU timing unavailable in CPU Usage header (-- ms).

Single selected-frame sample only; no measured average or established FPS improvement. Do not compare as identical workload to baseline frame 4116. Next collect Rendering and Frame Timing for this same After frame, then save After capture separately.

## After: selected frame 409, CPU and Rendering

Evidence: Evidence/AfterBuildings-CPU-frame409.png (409/1131 while recording), Evidence/AfterBuildings-Rendering-frame409.png (409/1132 stopped). Same selected index retained across stopping recording.
- CPU Usage header: 6.10 ms; PlayerLoop: 6.08 ms
- GfxDeviceD3D12.WaitForLastPresent: 3.51 ms; nested DXGI.WaitOnSwapChain: 3.50 ms, not additive
- Main-thread Inl_UniversalRenderTotal: 1.42 ms
- Selected render-thread RenderLoop block: 2.28 ms, not total GPU time
- Batches: 2,578
- SetPass Calls: about 1.2k (rounded details; graph about 1.17k)
- Draw Calls: about 2.6k (rounded)
- Triangles: about 254.9k
- Vertices: about 380.3k
- Shadow Casters: 1,249
- Used Textures: 63 / 15.3 MB
- Render Textures: 107 / 0.63 GB (reported render texture footprint; not total process memory)
- Used Buffers: 452 / 12.4 MB

Compared descriptively with baseline frame 834: batches 4269 -> 2578; triangles about 715.6k -> 254.9k; vertices about 1.2M -> 380.3k. Different runtime frames/workloads; not isolated building-only cost, not capture averages, not proof of an FPS increase. Render texture metric is higher in After sample and should not be described as a total-memory saving. Need Frame Timing for After and saved After capture. Do not substitute baseline frame 4116 timing for baseline frame 834 CPU/Rendering as if all metrics simultaneous.

## After Frame Timing: frame 409 / 1132

Evidence: Evidence/AfterBuildings-FrameTiming-frame409.png.
- CPU Total Frame Time: 6.17 ms (Frame Timing module; separate from CPU Usage 6.10 ms).
- GPU Frame Time: displayed 0 ns. Treat as unavailable/invalid for this sample, not zero GPU work or a measured improvement to zero.
- Graph contains nonzero GPU samples interspersed with zeros. Next inspect a nearby recorded frame with a nonzero GPU value, labeling its frame separately; no new recording required yet. Do not pair that neighboring GPU value with frame 409 CPU as if simultaneous.

## After Frame Timing: frame 508 / 1132 (valid nonzero GPU sample)

Evidence: Evidence/AfterBuildings-FrameTiming-frame508.png. Recording appears stopped.
- GPU Frame Time: 3.02 ms
- CPU Total Frame Time: 3.99 ms
- Rendering graph labels, rounded: Batches approximately 2.13k; SetPass Calls 780; Triangles approximately 216.71k; Vertices approximately 311.08k.

This frame was selected because frame 409 GPU timing displayed zero, not chosen as a capture average or representative performance statistic. Keep CPU/GPU pair together and separate from frame 409 Rendering/CPU Usage. No claim of a measured percentage speedup or stable FPS improvement from this selected sample. Before final validation, save this After capture separately and analyze comparable gameplay ranges from saved Before/After captures, including frame-time distribution and nonzero GPU sample coverage.

## Saved capture audit (2026-12-07)

All three .data files in project-root ProfilerCaptures load successfully through Unity ProfilerDriver. Per-frame CSV exports saved in Docs/FinalProject/ProfilerAnalysis. Raw counter time units are nanoseconds; CPU Usage frameTimeMs and sample durations are milliseconds. Missing CPU Active Time counters were left blank, not replaced with zero. Profiler history limit was raised temporarily to 20,000 then restored to 2,000; reloading still returned 2,000 frames for each Before file and 1,132 for After.

- Baseline_OldBuildings_Cars4.data: 2,000 frames, sum CPU Usage frame durations about 12.80 s. Begins with low-render-count frames before a loading spike; full capture is not a proven gameplay-only segment.
- Baseline_OldBuildings_Cars4_FrameTiming.data: 2,000 frames, sum CPU Usage frame durations about 12.27 s. Its saved thumbnail shows PAUSED, which establishes the thumbnail's state at save time only; it does not prove that all recorded frames were paused. Need confirm whether pause overlapped the recorded range.
- After_NewBuildings_Cars4_FrameTiming.data: 1,132 frames, sum CPU Usage frame durations about 66.10 s, dominated by display frame 805 at 60,007.91 ms. Whole-capture mean would be misleading without understanding the interruption. Do not simply discard and call remaining frames a controlled comparison.

After frame 805: PlayerLoop 60,007.87 ms, while URP Total 1.5319 ms and WaitForLastPresent 5.8023 ms. SetPlayerPause, playerPaused.Invoke and SetPlayerFocus markers are present. This is consistent with a pause/focus-related interruption, but the exact cause is not established. It is not evidence of a 60-second building-rendering workload. See ProfilerAnalysis/AfterSpike805.txt.

GPU counter zeros: Before 358/2000 and 334/2000; After 349/1132. Positive-sample GPU timing can be analyzed with coverage stated; zero values are not zero rendering cost. Frame Timing Manager timings may be delayed relative to CPU Usage sampling; do not infer marker-level causality by pairing counters at a display index.

Exploratory descriptive statistics stored in ProfilerAnalysis/capture-audit.json are NOT final validation. Source frames differ in loading, save-time pause state, duration, character/UI workload, focus interruption, and zero-GPU coverage. Do not put a percent FPS improvement on slides from these whole-file medians. Existing selected-frame evidence remains valid with its frame/module labels and limitations. Next confirm whether pause/focus changes overlapped recording before deciding whether comparable ranges can be reused or controlled captures are needed.


## สรุปสำหรับสไลด์: เปรียบเทียบช่วงต้นหลังโหลดฉาก (ผลเบื้องต้น)

วิธีเลือกช่วง: ใช้ Baseline_OldBuildings_Cars4.data และ After_NewBuildings_Cars4_FrameTiming.data โดยหาจุดเข้าสู่ฉากที่ Batches >= 1,000 ครั้งแรก (Before เฟรม 49; After เฟรม 7) รอให้เฟรมโหลดนั้นสิ้นสุด เว้น 0.5 วินาที แล้วเลือก 3 วินาทีถัดไปตามเวลาเริ่มเฟรม CPU Usage ใช้ทุกเฟรมในช่วง ไม่คัดเฉพาะเฟรมที่เร็ว และไม่ตัดเฟรมกระตุกภายในช่วงออก

Before: เฟรมที่โหลดกลับมาเป็น 126–586 จำนวน 461 เฟรม รวมเวลา 3.004 วินาที
After: เฟรมที่โหลดกลับมาเป็น 109–725 จำนวน 617 เฟรม รวมเวลา 3.001 วินาที
เลขเฟรมเป็นดัชนีแบบ 1-based หลังโหลดไฟล์ อาจต่างจากเลขขณะ Record เดิม

ตัวเลขพร้อมใส่สไลด์ (ค่ามัธยฐาน ยกเว้นแถวที่ระบุ P95):
- CPU Usage Frame Time: 6.13 → 4.83 ms ลด 21.2%
- CPU Usage Frame Time P95: 9.16 → 6.91 ms ลด 24.6% (95% ของเฟรมมีค่าไม่เกินค่านี้ในช่วงที่เลือก)
- GPU Frame Time: 3.54 → 3.01 ms ลด 14.9% (ใช้เฉพาะค่าบวก; Before 383/461 เฟรม หรือ 83.1%, After 427/617 เฟรม หรือ 69.2%)
- Batches: 3,934 → 2,223 ลด 43.5%
- SetPass Calls: 1,900 → 876 ลด 53.9%
- Triangles ที่เรนเดอร์: 667,122 → 217,044 ลด 67.5%
- Vertices ที่เรนเดอร์: 1,157,639 → 317,088 ลด 72.6%
- URP Total บน Main Thread: 1.746 → 1.578 ms ลด 9.6% เป็น marker ย่อย ไม่ใช่ CPU active ทั้งหมด

ข้อความสรุปสำหรับพูด:
“หลังเปลี่ยนตึกเดิมเป็นโมเดลของเพื่อนและลด Material Slots เราพบว่าช่วงต้นหลังโหลดฉากที่เลือกเทียบ 3 วินาที มีค่ามัธยฐาน Batches ลดลง 43.5% และ Triangles ลดลง 67.5% ขณะที่ CPU Frame Time ลดจาก 6.13 เป็น 4.83 ms และ GPU ลดจาก 3.54 เป็น 3.01 ms ผลนี้แสดงแนวโน้มว่าภาระการเรนเดอร์ลดลง โดยแลกกับรูปทรง สี และรายละเอียดอาคารที่เปลี่ยนไป”

เชิงอรรถที่ควรอยู่บนสไลด์:
“ผลเบื้องต้นจากช่วง 3 วินาทีต่อ Build; NPC/เหตุการณ์ไม่ใช่ replay เดียวกัน; GPU คำนวณเฉพาะค่าบวก ไม่ใช่ผลรับรอง FPS ทั้งรอบ”

ความโปร่งใสและข้อจำกัด:
- Before เฟรม 301 ที่ CPU Usage 135.04 ms ยังคงอยู่ในช่วงสถิติ จึงไม่อ้างว่ากระตุกหมดแล้วหรือทุกเฟรมผ่าน 60 FPS
- After เฟรม 805 ยาว 60 วินาทีอยู่นอกช่วง 109–725 ตั้งแต่การเลือกด้วยกฎเดียวกัน ไม่ใช่การลบ outlier ภายในช่วงทิ้ง
- ค่ามัธยฐานและ P95 ในช่วงทั้งสองอยู่ต่ำกว่า 16.67 ms แต่ Before มี 1 เฟรมเกินเกณฑ์ ส่วน After ไม่มีในช่วงนี้ เป็นช่วงสั้น ไม่ใช่การรับรอง sustained 60 FPS
- ไม่แปลง reciprocal ของ CPU median เป็น FPS ที่วัดจริง และไม่อ้างว่า FPS เพิ่ม 21.2%
- ไม่สรุปว่าตึกเป็นคอขวดหลักที่ทำให้เกมต่ำกว่า 60 FPS เพราะหลักฐานเดิมไม่ได้แสดงปัญหานั้น และ CPU มีช่วงรอ present อยู่ด้วย
- เปลี่ยนทั้ง geometry, material layout, textures และการจัดวางคู่ตึก ไม่ใช่ทดสอบลด polygon อย่างเดียว
- เมื่อเทียบช่วง 1, 2 และ 3 วินาทีตามจุดเริ่มเดียวกัน แนวโน้มเหมือนกัน: CPU median ลด 20.5–24.5%, GPU median ลด 14.3–14.9%, Batches ลด 43.0–43.5%, Triangles ลด 67.5–69.4% แต่ความสอดคล้องนี้ไม่แทนการทดลองซ้ำ
- Before_FrameTiming ช่วง 0.5–3.5 วินาที ให้ CPU median 6.07 ms และ GPU ค่าบวก median 3.68 ms ใช้ตรวจแนวโน้มเท่านั้น ไม่ใช้แทน Before หลักที่จับต้นโหลดได้
- Render Textures Bytes median ในช่วงหลักเพิ่มจาก 562,579,624 เป็น 675,825,832 bytes; อายุการใช้ resource และสภาพการบันทึกอาจต่างกัน จึงไม่มีข้อสรุปว่า memory รวมลดลง

ข้อมูลทำซ้ำ: ProfilerAnalysis/comparison-windows.json เก็บขอบเขตเฟรม สูตร สถิติ ข้อจำกัด และ SHA-256 ของไฟล์ต้นทาง; before-selected-window.csv และ after-selected-window.csv เก็บค่ารายเฟรมที่ใช้จริง P95 คำนวณแบบ nearest-rank เวลาของ counter แปลงจาก nanoseconds เป็น milliseconds

## สาเหตุเฟรมกระตุก 135 ms: ยืนยันจาก Sample ใน Before

ไฟล์ Baseline_OldBuildings_Cars4.data เฟรม 301 (ดัชนีหลังโหลดแบบ 1-based): CPU Usage Main Thread 135.0437 ms, PlayerLoop 135.0117 ms

เส้นทางที่กินเวลา: SandwichGameController.Update() [Invoke] 130.9068 ms → SoundManager.GetHandle 130.3476 ms → SoundManager.LoadFMODSound 130.3440 ms ทั้งหมดเป็นเวลาซ้อนกัน ไม่บวกกัน

SoundManager.LoadFMODSound ครอบคลุมประมาณ 96.5% ของ CPU frame ในเฟรมนี้ และภายในมีการอ่านไฟล์แบบ synchronous 719 File.Read samples (รวมประมาณ 10.32 ms; อยู่ภายใน native load 130.34 ms) ส่วนที่เหลือของ native load ไม่ได้แยกจนระบุว่าเป็น decode, disk latency หรือ engine setup แต่ละส่วนได้แน่ชัด

หลักฐานแยกสาเหตุ:
- URP Total บน Main Thread 1.8457 ms ไม่ใช่ 135 ms
- Instantiate ในเฟรมนี้รวม 0.2539 ms จึงไม่ใช่ตัวหลักของ spike นี้
- ไม่พบ GC.Collect หรือ GC.CollectIncremental ใน Main Thread เฟรมนี้ (มี GC.Alloc ขนาดเวลาเล็ก; allocation ไม่ใช่ collection)
- ไม่พบ SetPlayerPause หรือ SetPlayerFocus ใน Main Thread เฟรมนี้; มี PauseMenu.Update ตามปกติ 0.0006 ms ซึ่งไม่ได้พิสูจน์การ Pause
- Render Thread รอคำสั่ง Main Thread (Gfx.WaitForGfxCommandsFromMainThread 130.6561 ms) สอดคล้องกับ Main Thread ติดอยู่ใน audio loading ไม่ใช่สรุปว่า GPU วาดนาน 130 ms
- CPU เฟรมข้างเคียง: 299 = 4.4918 ms; 300 = 8.8787 ms; 301 = 135.0437 ms; 302 = 12.4059 ms; 303 = 8.3717 ms

ตรวจโค้ดและ metadata: GameAudio.Build โหลด AudioClip ด้วย Resources.Load และนำไป Play/PlayOneShot ภายหลัง ตัวอย่างไฟล์ RawMeatFrying.mp3 และ CustomerTimeLow01.mp3 ตั้ง loadType=0 (Decompress On Load), preloadAudioData=0, loadInBackground=0 ซึ่งสอดคล้องกับการโหลดข้อมูลเสียงช้าตอนเริ่มใช้งาน แต่ sample ที่ดึงมาไม่ยืนยันชื่อคลิปที่ทำให้ spike นี้ จึงยังไม่อ้างว่าเป็นคลิปใดแน่นอน หรือว่า Resources.Load ใน Awake เป็นจุดที่ใช้ 130 ms

ข้อเสนอแก้ขั้นต่อไป: เตรียมและโหลดข้อมูล AudioClip ที่ต้องใช้ในช่วง loading ก่อนเริ่มรอบ โดยรอ loadState=Loaded ก่อนใช้งานจริง พิจารณา Preload Audio Data/Load In Background และ load type แยกระหว่าง SFX สั้นกับเพลง/ambience ยาว ทดสอบ cold launch และครั้งแรกของ action ที่เล่นเสียงเดิมหลังแก้ รวม memory/loading-time trade-off ไม่เพียงจับเสียงเดิมที่ถูก cache แล้ว และไม่แก้ด้วยการ mute เสียงเพื่ออ้างว่า workload เท่าเดิม

ข้อความพรี:
“พบ spike 135 ms ที่ Main Thread โดย SoundManager.LoadFMODSound ใช้ 130.34 ms หรือประมาณ 96.5% ของเฟรม ทำให้ Render Thread รอคำสั่ง จุดที่ควรแก้ต่อคือการเตรียมข้อมูลเสียงก่อนเริ่มเล่น ไม่ใช่ลดจำนวนตึกหรือทำ Object Pooling เพื่อแก้ spike นี้”

บันทึกนี้แทนข้อสงสัยเดิมว่าการสลับหน้าต่างอาจเป็นสาเหตุของ Before เฟรม 301: หลักฐานเจาะเฟรมชี้ synchronous audio loading โดยตรง ส่วน After เฟรม 805 ยังคงเป็นอีกเหตุการณ์และห้ามปนสาเหตุ

หลักฐานทำซ้ำ: ProfilerAnalysis/BeforeSpike301-samples.csv และ BeforeSpike301-diagnosis.json ยังไม่ได้แก้ GameAudio หรือ AudioImporter ในขั้นตรวจนี้

## Audio preload implementation and validation

Implemented GameAudio.PrepareForGameplay: request AudioClip.LoadAudioData for unique gameplay clips, await Loading -> Loaded before enabling gameplay, and delay music/ambience start until prepared. Loop and one-shot playback guard against unprepared/unloaded clips. Controller shows a generic preparation banner, keeps round clock/gameplay inactive, then calls BeginGame after preparation. Background loading enabled for 12 gameplay MP3 AudioImporters; compression/load type and preloadAudioData settings otherwise retained. Disabled restaurant ambience is not explicitly preloaded; 11 imported active clips plus seven generated tones/chords were loaded in the test. Startup preparation spreads requests across frames. Failed clips warn and are skipped rather than forcing an on-demand synchronous retry during gameplay.

Original code and import settings backed up in Designs/Backups/AudioPreload-20261207-151839. Source changes: GameAudio.cs, SandwichGameController.cs, HudView.cs, and 12 audio .meta files.

Validation: Unity player compilation and standalone development test build completed. Runtime functional harness confirmed gameplay gating, 18 loaded clips, one-shot calls exercised, music + city ambience + all three frying loops played. Test build started from a new process. Output stored in ProfilerAnalysis/AudioPreload-functional-test.txt and AudioPreload-functional-runtime.log. The logged 3.645s includes test scene transition/startup and is NOT a measured added loading-time regression or comparative performance result. Earlier Editor Play-mode batch test did not complete due Editor/import lifecycle errors; standalone functional test was used instead. Temporary test scripts and symbol-gated runtime harness removed from source after test; Builds/AudioPreloadValidation is a self-quitting diagnostic build, not the user measurement build.

Still unverified: whether the original 130ms LoadFMODSound spike is eliminated during the corresponding first-use action in a normal cold-start measurement build; steady memory/loading-time cost. Do not claim a measured speedup yet.

Measurement procedure for audio optimization (separate from building change):
1. Retain the existing new-building Build made before audio fix as BeforeAudio. Use a new normal Build with audio fix as AfterAudio. Both must use new buildings, same traffic, camera, resolution, Render Scale, quality, Development Build / Autoconnect Profiler settings and audio volume. Do not use old-building Before as the controlled audio comparison (it still demonstrates the diagnosed 135ms mechanism).
2. Fully quit and relaunch each executable for each first-use test; retry/restart within the same process is insufficient because decoded audio can stay cached. Do not Clear/record only after the problematic first sound has already played.
3. Enable CPU Usage and Audio modules before capture. Enable Memory if measuring Audio Used Memory; retain the same modules and call-stack/deep-profiling settings on both sides. Record startup separately from gameplay because the optimization intentionally moves work into preparation.
4. On both versions perform the same ordered first-use actions: pick up food, drop raw meat on grill, let it cook (and burn for the burned loop), serve a customer; use the same observation duration and do not pause or switch to Frame Debugger mid-recording. Exact clip from original spike is unknown, so testing pickup alone is insufficient.
5. For each first-use action inspect Main Thread frame duration, SoundManager.LoadFMODSound duration/occurrences and parent call path. Record worst gameplay frame and P95 over the action range; exclude startup only with explicit boundaries, not selective spike removal. Also record preparation/loading duration and Audio Used Memory at the same gameplay phase to show trade-offs. Repeat three independent process launches per version if claiming reproducible spike removal.
6. Save Audio_Before_Run1.data and Audio_After_Run1.data (then Run2/3) separately in ProfilerCaptures/Audio. Keep screenshots of the first-use spike/marker and audio-memory readings. No post-fix numbers have been collected by the user yet.
