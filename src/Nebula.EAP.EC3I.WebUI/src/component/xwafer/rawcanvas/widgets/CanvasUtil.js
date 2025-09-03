export default class CanvasUtil {

    /**
     * original画布在保持放大缩小的同时保持宽高比，并绘制在target画布的中心
     * @param {*} targetCtx 
     * @param {*} originalCvs 
     * @param {*} targetWidth 
     * @param {*} targetHeight 
     * @returns 
     */
    static drawScaleAndCentered(targetCtx, originalCvs, targetWidth, targetHeight) {
        const originalWidth = originalCvs.width;
        const originalHeight = originalCvs.height;
        const ratio = originalWidth / originalHeight;

        // 计算绘制尺寸
        let drawWidth;
        let drawHeight;
        if (targetWidth / ratio < targetHeight) {
            drawWidth = targetWidth;
            drawHeight = targetWidth / ratio;
        } else {
            drawHeight = targetHeight;
            drawWidth = drawHeight * ratio;
        }

        // 计算画布上图像的中心点
        const canvasWidth = targetCtx.canvas.width;
        const canvasHeight = targetCtx.canvas.height;
        const drawX = (canvasWidth - drawWidth) / 2;
        const drawY = (canvasHeight - drawHeight) / 2;

        // 绘制图像到目标画布的中心
        targetCtx.drawImage(originalCvs, 0, 0, originalWidth, originalHeight, drawX, drawY, drawWidth, drawHeight); 
    }

    /**
     * original画布在放大缩小的同时保持宽高比，并绘制在target画布的(0,0)点
     * @param {*} targetCtx 
     * @param {*} originalCvs 
     * @param {*} targetWidth 
     * @param {*} targetHeight 
     * @returns 
     */
    static drawScale(targetCtx, originalCvs, targetWidth, targetHeight) {
        const originalWidth = originalCvs.width;
        const originalHeight = originalCvs.height;
        const ratio = originalWidth / originalHeight;

        // 如果目标宽高更接近宽度，按宽度缩放
        if (targetWidth / ratio < targetHeight) {
            targetHeight = targetWidth / ratio;
        } else { // 如果目标宽高更接近高度，按高度缩放
            targetWidth = targetHeight * ratio;
        }

        targetCtx.drawImage(originalCvs, 0, 0, originalWidth, originalHeight, 0, 0, targetWidth, targetHeight); 
    }

    /**
     * 将整个画布放大或缩小
     * @param {*} sourceCanvas 
     * @param {*} scaleFactor 
     * @returns 
     */
    static scaleCanvas(sourceCanvas, scaleFactor) {
        // 验证输入
        if (!(sourceCanvas instanceof HTMLCanvasElement)) {
            throw new Error('sourceCanvas must be a valid HTMLCanvasElement');
        }
        if (typeof scaleFactor !== 'number' || scaleFactor <= 0) {
            throw new Error('scaleFactor must be a positive number');
        }
        //
        const sourceCtx = sourceCanvas.getContext('2d');
        const w = sourceCanvas.width;
        const h = sourceCanvas.height

        // 创建一个新的canvas元素
        const tempCvs = document.createElement('canvas');
        const tempCtx = tempCvs.getContext('2d');
        
        // 根据缩放比例设置新canvas的尺寸
        tempCvs.width = w * scaleFactor;
        tempCvs.height = h * scaleFactor;
        
        // 使用getImageData从源canvas获取图像数据
        const imageData = sourceCtx.getImageData(0, 0, w, h);
        
        // 在新canvas上绘制放大的图像数据
        tempCtx.putImageData(imageData, 0, 0);
        
        // 返回新的canvas元素
        return tempCvs;
    }

    /**
     * 两点确定一个矩形
     * @param {*} ctx 
     * @param {*} pointA 
     * @param {*} pointB 
     * @param {*} fillColor 
     * @param {*} strokeColor 
     */
    static drawRect(ctx, pointA, pointB, fillColor, strokeColor){ 
        const rectX = Math.min(pointA.x, pointB.x);
        const rectY = Math.min(pointA.y, pointB.y);
        const rectWidth = Math.abs(pointB.x - pointA.x);
        const rectHeight = Math.abs(pointB.y - pointA.y);

        //设置矩形样式
        ctx.fillStyle = fillColor;
        ctx.strokeStyle = strokeColor;
        //绘制填充的矩形
        !!fillColor && ctx.fillRect(rectX, rectY, rectWidth, rectHeight);
        //绘制选中的矩形边框
        !!strokeColor && ctx.strokeRect(rectX, rectY, rectWidth, rectHeight);
    }

    /**
     * 以x，y为圆心，radius为半径画一个从0度到360度的弧形
     * @param {*} ctx 
     * @param {*} x 
     * @param {*} y 
     * @param {*} radius 
     * @param {*} fillColor 
     * @param {*} strokeColor 
     */
    static drawCircle(ctx, x, y, radius, fillColor='white', strokeColor='#cccccc') {
        ctx.beginPath(); // 开始创建新的路径
        ctx.arc(x, y, radius, 0, 2 * Math.PI);
        if(!!fillColor){
            ctx.fillStyle = fillColor; // 设置圆的填充色
            ctx.fill(); // 填充圆
        }
        if(!!strokeColor){
            ctx.strokeStyle = strokeColor; //设置边框的颜色
            ctx.lineWidth = 1; // 设置边框的宽度 
            ctx.stroke(); // 绘制边框
        }       
        ctx.closePath(); // 关闭路径的子路径，并将路径的起点和终点连接起来，形成一个封闭的图形
    }  

    /**
     * 截取画布选中部分的内容
     * @param {*} ctx 
     * @param {*} x 
     * @param {*} y 
     * @param {*} width 
     * @param {*} height 
     * @returns 
     */
    static getImageData(ctx, x, y, width, height){
        //获取选择的canvas部分
        const selectedPart = ctx.getImageData(x, y, width, height); 
        //创建原始画布
        const tempCanvas = document.createElement('canvas');
        const tempCtx = tempCanvas.getContext('2d');
        //设置原始画布的宽高
        tempCanvas.width = Math.abs(width);
        tempCanvas.height = Math.abs(height); 
        //原始画布存放选择的canvas部分
        tempCtx.putImageData(selectedPart, 0, 0);
        return tempCtx.canvas;
    }
}