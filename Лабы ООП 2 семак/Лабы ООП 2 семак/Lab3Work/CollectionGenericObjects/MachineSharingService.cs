using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab3Work.CollectionGenericObjects;
using Lab3Work.Drawnings;

namespace Lab3Work.CollectionGenericObjects
{
    /// <summary>
    /// Реализация абстрактной компании - каршеринг
    /// </summary>
    public class MachineSharingService : AbstractCompany
    {
        public MachineSharingService(int picWidth, int picHeight, ICollectionGenericObjects<DrawningMachine> collection) : base(picWidth, picHeight, collection)
        {
        }

        protected override void DrawBackgound(Graphics g)
        {
            Pen pen = new(Color.Black);
            int startX = 0;
            int startY = 0;
            g.DrawLine(pen, startX, startY, _placeSizeWidth - 50, startY); // верхняя первая линия
            for (int i = 1; i <= (_pictureWidth / _placeSizeWidth) * (_pictureHeight / _placeSizeHeight); i++)
            {
                g.DrawLine(pen, startX, startY, startX, startY + _placeSizeHeight); // левая вертикальная линия
                g.DrawLine(pen, startX, startY + _placeSizeHeight, startX - 50 + _placeSizeWidth, startY + _placeSizeHeight);// верхние остальные и нижняя линия
                startY += _placeSizeHeight;
                if (startY + _placeSizeHeight > _pictureHeight)
                {
                    startX += _placeSizeWidth;
                    startY = 0;
                    if (i + 1 <= (_pictureWidth / _placeSizeWidth) * (_pictureHeight / _placeSizeHeight))
                    {
                        g.DrawLine(pen, startX, startY, startX + _placeSizeWidth - 50, startY); // две остальные верхние линии
                    }
                }
            }
        }

        protected override void SetObjectsPosition()
        {
            if (_collection == null || _collection.Count == 0)
                return;
            int startX = _placeSizeWidth * ((_pictureWidth / _placeSizeWidth) - 1);
            int startY = _placeSizeHeight * ((_pictureHeight / _placeSizeHeight) - 1);
            for (int i = 0; i < (_pictureWidth / _placeSizeWidth) * (_pictureHeight / _placeSizeHeight); i++)
            {
                if (_collection?.Get(i) != null)
                {
                    _collection?.Get(i)?.SetPictureSize(_pictureWidth, _pictureHeight);
                    _collection?.Get(i)?.SetPosition(startX + 2, startY + 2);
                }
                startX -= _placeSizeWidth;
                if (startX < 0)
                {
                    startY -= _placeSizeHeight;
                    startX = _placeSizeWidth * ((_pictureWidth / _placeSizeWidth) - 1);
                }
            }
        }
    }
}
