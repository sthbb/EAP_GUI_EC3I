import _ from 'lodash'

export const cloneDeep = (obj) => {
  return _.cloneDeep(obj)
}

//下载JSON文件
export const downloadJSON = (storageObj) => {
  const dataStr =
    'data:text/json;charset=utf-8,' +
    encodeURIComponent(JSON.stringify(storageObj, null, 2))
  const dlAnchorElem = document.createElement('a')
  dlAnchorElem.setAttribute('href', dataStr)
  dlAnchorElem.setAttribute('download', 'graphyList.json')
  dlAnchorElem.click()
}
//读取上传的JSON文件内容
export const upLoadJSON = function (callback) {
  function onChange(event) {
    const reader = new FileReader()
    reader.onload = onReaderLoad
    reader.readAsText(event.target.files[0])
  }
  function onReaderLoad(event) {
    //console.log(event.target.result);
    const obj = JSON.parse(event.target.result)
    callback(obj)
  }
  const fileUploadElement = document.createElement('input')
  fileUploadElement.setAttribute('type', 'file')
  fileUploadElement.setAttribute('accept', 'application/json')
  fileUploadElement.addEventListener('change', onChange)
  fileUploadElement.click()
}
//节流
export const throttle = (func, wait) => {
  return _.throttle(func, wait, {
    leading: true,
    trailing: true,
  })
}
