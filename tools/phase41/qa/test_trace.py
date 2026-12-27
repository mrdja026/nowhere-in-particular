"""Small checks independent of the game and captured traces."""
import unittest
from pathlib import Path
from importlib.util import module_from_spec, spec_from_file_location
spec=spec_from_file_location("felltrace",Path(__file__).with_name("trace.py"))
t=module_from_spec(spec)
spec.loader.exec_module(t)
class Tests(unittest.TestCase):
    def test_strict(self):
        self.assertTrue(t.perf([8.33]*500)['strictPass'])
        self.assertFalse(t.perf([4]*1000+[8.3301])['strictPass'])
        self.assertEqual(t.perf([4]*1000+[8.3301])['slow'],1)
    def test_no_spurious_lap(self):
        d=dict(x=[0,1,2,1,0,300,0,1100,1400],y=[0]*9,z=[0]*9,offset=[.12]*9,contacts=[4]*9,index=list(range(9)),speed=[20]*9)
        self.assertEqual(t.travel(d)['lapReturns'],[])
    def test_physical_returns(self):
        d=dict(x=[0,1100,900,11,1,6,1100,0],y=[0]*8,z=[0]*8,offset=[.1]*8,contacts=[4]*8,index=list(range(8)),speed=[20]*8,
               simTime=list(range(8)),chunkMs=[.4]*8,ms=[5]*8,rss=[500]*8,unity=[300]*8,gc=[0]*8)
        r=t.travel(d)['lapReturns']
        self.assertEqual([(x['first'],x['end']) for x in r],[(0,4),(4,7)])
    def test_growth(self):
        self.assertEqual(t.memory(range(1,32))['growth'],28)
        self.assertIsNone(t.memory([1]*9))
if __name__=='__main__':unittest.main()
