using System.Collections.Generic;

namespace Ui;

public class SortRequestMessageByDate : IComparer<RequestMessage>
{
	int IComparer<RequestMessage>.Compare(RequestMessage x, RequestMessage y)
	{
		return x.requestDate.CompareTo(y.requestDate);
	}
}
