export class Ball {
  constructor(canvas, paint, x, y, radius) {
    this.canvas = canvas
    this.paint = paint
    this.paint.fillStyle = 'purple'
    this.x = x
    this.y = y
    this.radius = radius
  }
  /*绘制
   */
  draw() {
    this.paint.clearRect(0, 0, this.canvas.width, this.canvas.height)
    this.paint.beginPath()
    this.paint.arc(this.x, this.y, this.radius, 0, 360, false)
    this.paint.fill()
    this.paint.closePath()
  }

  isClicked(x_mouse, y_mouse) {
    let dist = Math.sqrt((x_mouse - this.x) ** 2 + (y_mouse - this.y) ** 2)
    return dist <= this.radius
  }
}
