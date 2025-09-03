export class MouseEventListener {
  constructor(canvas) {
    this.target = canvas
    this.funcMap = new Map()
  }

  addListener(e, func) {
    this.funcMap.set(e, func)
    this.target.addEventListener(e, this.onE.bind(this))
  }

  onE(event) {
    let x_doc = event.clientX // 相对于document的位置
    let y_doc = event.clientY
    let rect = this.target.getBoundingClientRect() // 这里无需再考虑margin
    let x = x_doc - rect.left
    let y = y_doc - rect.top

    let type = event.type
    let func = this.funcMap.get(type)
    if (null != func) {
      func(x, y)
    }
  }
}
