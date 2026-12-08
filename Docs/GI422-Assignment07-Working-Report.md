# GI422 Assignment 07 — Bottleneck Diagnosis Report [Group]

โปรเจกต์: Hamburgy (`Sandwich-Game`) · ชื่อกลุ่ม: รอระบุ

เอกสารนี้เป็นบันทึกระหว่างทำงานสำหรับนำไปกรอกแบบฟอร์มงานกลุ่มภายหลัง ผลจาก Unity Editor ในงานก่อนหน้าไม่ใช่ Baseline ของงานนี้

## 1. สถานะและเงื่อนไขการวัด

- 17 พ.ย. 2026: ผู้ทำรายงานยืนยันว่าสร้าง Build แล้ว เปิด `.exe` และเข้าไปถึงเคาน์เตอร์ได้ ยังไม่ยืนยันว่า Profiler เชื่อมกับ Player และยังไม่มีผล Baseline
- ตรวจจากโปรเจกต์: Unity `6000.7.0b3`, URP `17.7.0`; Scene List คือ `Menu` → `SampleScene`
- ค่าในโปรเจกต์: Standalone ใช้ Quality `PC`, VSync ปิด, Render Scale `1.0`; สคริปต์ใน `SampleScene` ตั้ง `Application.targetFrameRate = 60` ต้องยืนยันค่าจริงใน Build และไม่ใช้เพดาน FPS เป็นหลักฐานว่าฉากมีภาระเพียงพอ
- รอบันทึกจากเครื่องและ Build ที่ใช้วัด: CPU, GPU, RAM, OS, ชื่อหรือโฟลเดอร์ Build, สถานะ Development Build, Profiler target, ความละเอียดจริง (แผน: 1920×1080), Quality, VSync และ FPS cap ของแต่ละฉาก

## 2. จุดวัดที่วางแผนไว้

1. **Menu — หน้าหลัก:** `Assets/Scenes/Menu.unity` เปิดเกมแล้วค้างที่หน้าแรก ใช้กล้องเดิมและวางเมาส์คงที่ เป็นจุดอ้างอิงหลังโหลดเสร็จ
2. **SampleScene — เคาน์เตอร์มองออกไปทางเมือง:** `Assets/Scenes/SampleScene.unity`, `Assets/Prefabs/POLYGON_City_Objects.prefab` กด Play จากเมนู รอลูกค้าเข้าที่ ใช้กล้องเดิม เป็นตัวเต็ง GPU; ตัวแปรที่เสนอคือ Render Scale โดยคงเมืองและเส้นขอบไว้
3. **SampleScene — ตอนเปลี่ยนลูกค้า:** `Assets/Scripts/SandwichGame/CustomerFlow.cs` ใช้กล้องเคาน์เตอร์เดิม ปล่อยให้ลูกค้าหมดเวลารอ จับช่วงก่อน ระหว่าง และหลังเปลี่ยนลูกค้า เป็นตัวเต็ง CPU spike; ดูหลักฐานจาก Timeline ก่อนเลือกตัวแปรทดลอง
4. **SampleScene — หน้าผ่านวัน:** `Assets/SandwichGame/Resources/UI/LevelCompleteCanvas.prefab` กด N ใน Development Build ขณะเล่น แยกเฟรมเปิดครั้งแรกจากช่วงที่หน้าค้างอยู่ ตรวจต้นทุนการสร้าง UI และกล้อง Portrait สองตัว

สถานะทั้งสี่จุด: ยังไม่ได้ยืนยันว่า CPU-bound หรือ GPU-bound และยังไม่มีตัวเลขจาก Development Build

## 3. แบบบันทึกต่อจุดวัด

- **Baseline:** วันเวลา, ชื่อ Capture, จุดวัด, เงื่อนไข, ช่วงเฟรม, Frame Time / CPU / GPU (ms) และหลักฐาน ถ้า GPU ไม่แสดงให้ระบุว่าไม่มีข้อมูล แทนการใส่ 0
- **ก่อนเปลี่ยนค่า:** ลงเวลาและบันทึกสมมติฐาน ตัวแปรเดียวที่จะเปลี่ยน ค่าเดิม → ค่าใหม่ และคำทำนายเป็น ms ของ CPU/GPU หรือ Frame Time แนบหลักฐานคำทำนายก่อนทดลอง
- **หลังเปลี่ยนค่า:** ชื่อ Capture, ค่าที่วัดได้ในเงื่อนไขเดียวกัน, ส่วนต่างเป็น ms, ผลตรงกับคำทำนายหรือไม่, คอขวดที่หลักฐานสนับสนุน และข้อจำกัด

## 4. ขั้นถัดไป

ยืนยันว่าแถบด้านบนของ Unity Profiler แสดง Windows Player ของเกม `.exe` แทน `Play Mode` แล้วค่อยเก็บ Baseline ตัวแรกที่เคาน์เตอร์โดยยังไม่เปลี่ยนค่าใด ๆ

ก่อนส่ง: ย้ายผลและหลักฐานลง `GI422_Assignment_Bottleneck_Diagnosis_Template` ฉบับกลุ่ม เปลี่ยนชื่อไฟล์เป็นชื่อกลุ่ม และส่งคู่กับ Development Build ที่ใช้วัดจริง พร้อมวิธีเข้าทุกจุดวัด
