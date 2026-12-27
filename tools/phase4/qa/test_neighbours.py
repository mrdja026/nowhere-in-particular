"""Diagnostic invariants only. These are not player measurements."""
import unittest

import neighbours as qa


class DiagnosticChecks(unittest.TestCase):
    def test_exact_limits_and_edges(self):
        c = dict(ms=[8.33, 2, 8.3301], chunkMs=[4, 0, 3.9999],
                 allocatedBytes=[-1, 88, 109], gc=[1, 2, 2])
        first, last = qa.events(c)
        self.assertFalse(first["slow"])
        self.assertTrue(first["streamLimit"])
        self.assertTrue(last["slow"])
        self.assertFalse(last["streamLimit"])
        self.assertEqual([0, 1, 2], [r["offset"] for r in first["samples"]])
        self.assertEqual([-2, -1, 0], [r["offset"] for r in last["samples"]])
        self.assertEqual([None, None, 21], [r["allocatedBytesDelta"] for r in last["samples"]])
        self.assertEqual([None, 1, 0], [r["gcDelta"] for r in last["samples"]])

    def test_decile_floor_and_nearest_rank(self):
        samples = list(range(1,24))
        stats = qa.growth(samples)
        self.assertEqual(21, stats["delta"])
        self.assertEqual([1.5,3.5,5.5,8,10.5,12.5,15,17.5,19.5,22], stats["deciles"])
        self.assertEqual(22, qa.describe(samples)["p95"])
        self.assertIsNone(qa.growth([-1]*99))

    def test_repeated_traversal_uses_position_and_excludes_tail(self):
        x = [0, 1, 1100, 9, 3, 6, 1002, 8, 0, 6, 52]
        c = dict(x=x, z=[0]*len(x), ms=[4]*len(x), chunkMs=[1]*len(x))
        for k in ("simTime","rss","unity","loads","evictions","gc"):
            c[k] = list(range(len(x)))
        self.assertEqual([(0,4),(4,8)], [(r["first"],r["endExclusive"]) for r in qa.laps(c)])


if __name__ == "__main__":
    unittest.main()
