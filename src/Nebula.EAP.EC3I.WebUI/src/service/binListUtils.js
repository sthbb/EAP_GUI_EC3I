/**
 *
 *   wafermap binlist帮助类
 *
 */

// 数组元素去除制表符换行符回车符空
let filteredArray = function(binListArr){ 
    return binListArr.map(item => item.replace(/[\t\n\r\s]/g, ''))
                     .filter(item => item !== '')
}
export default {
    formatBinListToArray(binListStr){
        let newBinList = []
        let reg = RegExp(/[\t]/)
        if (binListStr.match(reg))
        {
            newBinList = filteredArray(binListStr.split('\t'))
        }
        else
        {
            newBinList = binListStr.split('')
        }
        return newBinList;
    },
    formatBinListToStr(binListArr){  
        // 数组元素去除制表符换行符回车符空
        const newBinList = filteredArray(binListArr) 
        const multiStr = newBinList.some(item => item.length > 1)
        if (!multiStr)
        {
            return newBinList.join('')
        }
        else
        {
            return newBinList.join('\t')
        }
    }
}