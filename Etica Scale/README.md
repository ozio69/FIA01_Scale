V1.1.7<br>
取消GP12檢查條件<br>

V1.1.6<br>
箱號檢查改成純數字9碼,ex:426054001

V1.1.5<br>
成品重量納入存檔條件<br>
箱重上下限調整為： 12.5kg/12.15kg<br>

V1.1.4<br>
setup.ini新增PDMaxWeight 與 PDMinWeight<br> 
代表不含包材的成品144pcs重量上下限<br>
UI新增顯示項目：成品重量上下限、純成品重量、包材重量值<br>

V1.1.3<br>
新增包材重量鈕,OP掃成品前需先秤包材重量<br>
存檔時計算重量是否在平均值內(扣除包材重量)<br>

V1.1.2<br>
移除 裝箱成品允許差距: ±7天 的功能<br>

V1.1.1<br>
移除 箱重超出上下限會播放音效的功能<br>

V1.1.0<br>
1.將主程式分拆成多個模組<br>
2.新增"連接器測試"檢查條件<br>

V1.0.7<br>
修改 Warning音效<br>
音效檔案放在程式目錄下的 sounds 資料夾內<br>

V1.0.6<br>
裝箱成品允許差距: ±7天

V1.0.5<br>
新增成品序號檢查功能<br>
若掃碼發現序號已存在，<br>
跳告警通知該序號已在xxx箱<br>

V1.0.4<br>
整箱成品不可超過3天<br>
以dgv視窗中第一筆成品生產日期為準，新增成品生產日期檢查功能<br>

V1.0.3<br>
新增樣品管理序號檢查表test_sn_list.txt<br>
支援熱更新<br>

V1.0.2<br>
新增掃碼槍防抖判定，避免重碼<br>

V1.0.1<br>
新增各工站檢查條件<br>
pcba_Result：Pass<br>
cell_Result：OK<br>
ultrasonic_Result：OK<br>
labpst_CellSN：不可以是空值 null<br>
labchk_Result：OK<br>
final_Result：OK<br>
pdwt_Result：OK<br>
gp12_Result：Pass<br>

箱號範例：SE25A16007
SE固定, YY為年, 例如24代表2024, M為月份, 1月為1, 10月為A, DD為天,
XXX為流水號(001~ZZZ)