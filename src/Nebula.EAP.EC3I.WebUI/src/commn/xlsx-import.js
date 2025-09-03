import * as XLSX from 'xlsx';

/**
 * xlsx 方式导入
 * @param e 所选文件
 * @param headerJson [key => value| 中文 => pojo属性]
 * @param handleResCallback 处理结果集[验证数据合法性]
 * @param errorCallback 处理异常
 */
export function import_sheet_to_json(e, headerJson, handleResCallback, errorCallback) {
    const files = e.target['files']
    const fileReader = new FileReader()
    fileReader.onload = (ev) => {
        try {
            const data = ev.target.result
            const workbook = XLSX.read(data, { type: 'binary' })
            let importData = []
            workbook.SheetNames.forEach((sheetName,sheetIndex)=> {
                let sheetData = XLSX.utils.sheet_to_json(workbook.Sheets[sheetName])
                if(sheetIndex == 0){
                    importData.push(sheetData)
                }else{
                    importData.concat(sheetData)
                }

                if(sheetIndex == 0 && importData.length == 0){
                    this.$XModal.message({ message: 'Excel文件有问题，请使用提供的标准模板导入!', status: 'warning' })
                    return;
                }
                if(importData.length >= 1501){
                    this.$XModal.message({ message: 'Excel数量过大，请分批导入，最大一次1500行!', status: 'warning' })
                    return;
                }
            });
            // console.log(importData[0]);
            let res = importData[0].map((item,index,arr) =>{
                let obj={}
                for(let key in item){
                    if (headerJson.hasOwnProperty(key)) {
                        obj[headerJson[key]]=item[key]
                    }/*else{
                        obj[key]=item[key]
                    }*/
                }
                return obj
            }).filter(v=>"{}"!=JSON.stringify(v))

            handleResCallback(res)
        }catch (e) {
            errorCallback(e)
        }
    }
    fileReader.readAsBinaryString(files[0])
}