import fs from 'file-saver';
import * as XLSX from 'xlsx';
import * as XLSXS from 'xlsx-style';

export function export_json_to_excel({
         json,
         fields,
         fileName,
         merges = [],
         autoWidth = true,
         bookType = 'xlsx'
    } = {}) {
        
    const exportColKeyArr = Object.keys(fields)    
    json.forEach(item => { 
        let exportRowKeyArr = Object.keys(item)   
        exportColKeyArr.filter(exportColKey=>!exportRowKeyArr.includes(exportColKey))
                       .forEach((emptyColKey)=>{item[fields[emptyColKey]] = ''})
        exportRowKeyArr.forEach((exportRowKey)=>{
            if (fields.hasOwnProperty(exportRowKey)) {
                item[fields[exportRowKey]] = item[exportRowKey]
            }
            delete item[exportRowKey]; //删除原先的对象属性
        })
    }) 
    fileName = fileName??'导出数据'
    let sheetName = 'Sheet1' //excel的文件名称
    let wb = XLSX.utils.book_new()  //工作簿对象包含一SheetNames数组，以及一个表对象映射表名称到表对象。XLSX.utils.book_new实用函数创建一个新的工作簿对象。
    let ws = XLSX.utils.json_to_sheet(json, { header: Object.values(fields) }) //将JS对象数组转换为工作表。
    if (merges.length > 0) {
        if (!ws['!merges']) ws['!merges'] = [];
        merges.forEach(item => {
            ws['!merges'].push(XLSX.utils.decode_range(item))
        })
    }
    //自适应列宽
    if(autoWidth){
        ws['!cols'] = autoResizeColWidth(json);
    }
    //自定义样式
    ws = selfDefStyles(ws);//wb.Sheets[wb.SheetNames[0]]

    wb.SheetNames.push(sheetName)
    wb.Sheets[sheetName] = ws

    let wbout = XLSXS.write(wb, {
        bookType: `${bookType}`,
        bookSST: false,
        type: 'binary'
    })
    fs.saveAs(new Blob([s2ab(wbout)],{ type: 'application/octet-stream' }),`${fileName}.${bookType}`)
}

const s2ab = s => {
    if (typeof ArrayBuffer !== 'undefined') {
        let buf = new ArrayBuffer(s.length)
        let view = new Uint8Array(buf)
        for (let i = 0; i != s.length; ++i) view[i] = s.charCodeAt(i) & 0xff
        return buf
    } else {
        let buf = new Array(s.length);
        for (let i = 0; i != s.length; ++i) buf[i] = s.charCodeAt(i) & 0xFF;
        return buf;
    }
}

function calculateColMaxWidth(colName) {
    let colLength=10;
    if(null == colName){
        return colLength;
    }

    if(colName.toString().charCodeAt(0) > 255){
        colLength=colName.toString().length * 2;
    }else{
        colLength=colName.toString().length;
    }
    return colLength;
}

function autoResizeColWidth(jsonDataList) {
    /*设置worksheet每列的最大宽度*/
    const colMaxWidth = jsonDataList.map(row => Object.getOwnPropertyNames(row).map(colName => {
        //首先计算出列宽
        let colLength = calculateColMaxWidth(colName)

        /*先判断是否为null/undefined*/
        const val = row[colName]
        if (val == null) {
            return {
                'wch': colLength
            };
        }
        /*再判断是否为中文*/
        else if (val.toString().charCodeAt(0) > 255) {
            let len2 = val.toString().length * 2
            return {
                'wch': Math.max(colLength, len2)
            };
        } else {
            let len = val.toString().length
            return {
                'wch': Math.max(colLength, len)
            };
        }
    }))
    /*以第一行为初始值*/
    let result = colMaxWidth[0];
    for (let i = 1; i < colMaxWidth.length-1; i++) {
        for (let j = 0; j < colMaxWidth[i].length; j++) {
            if (result[j]['wch'] < colMaxWidth[i][j]['wch']) {
                result[j]['wch'] = colMaxWidth[i][j]['wch'];
            }
        }
    }
    return result;
}

function selfDefStyles(wsInfo) {
    let borderAll = {  //单元格外侧框线
        top: {
            style: 'thin',
        },
        bottom: {
            style: 'thin'
        },
        left: {
            style: 'thin'
        },
        right: {
            style: 'thin'
        }
    };

    // 统一设置某一个行的样式
    for (let key in wsInfo) {
        if (wsInfo[key] instanceof Object) {
            wsInfo[key + ''].s = {
                border: borderAll,
                alignment: {
                    vertical: 'center'
                },
                font: {
                    sz: 11,
                    bold: false
                }
            }
        }
    }

    //设置主标题样式
    let tableTitleFont = {
        border: borderAll,
        alignment: {
            horizontal: 'center',   //水平居中对齐
            vertical: 'center'
        },
        font: {
            sz: 11,
            bold: true
        },
        // fill: {
        //     // fgColor: 1,
        //     patternType: 'solid'
        // }
    };
    let rangeStart = wsInfo['!ref'].split(":")[0].charAt(0);
    let rangeEnd = wsInfo['!ref'].split(":")[1].charAt(0);
    for (let index = rangeStart; index <= rangeEnd;) {
        wsInfo[index + '1'].s = tableTitleFont
        index = String.fromCharCode(index.charCodeAt(0) + 1)
    }
    return wsInfo;
}